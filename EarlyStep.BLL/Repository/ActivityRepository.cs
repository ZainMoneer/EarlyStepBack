using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ActivityRequests;
using EarlyStep.Contracts.DTOS.Responses.ActivityResponses;
using EarlyStep.Contracts.DTOS.Responses.AdminResponses;
using EarlyStep.Contracts.DTOS.Responses.CategoryResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

public class ActivityRepository : IActivityRepository
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ActivityRepository(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
    public async Task<List<ActivityResponse>> GetActivitiesAsync(
        ActivityType type,
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Activities
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .Where(x => x.Type == type && !x.IsDeleted);

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        var activities = await query
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return activities
            .Select(x => new ActivityResponse
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Slug = x.Slug,
                Type = x.Type.ToString(),
                CategoryId = x.CategoryId,
                CategoryName = x.Category?.Name ?? "",
                QuestionCount = x.QuestionCount ?? 0,
                CreatedById = x.CreatedById,
                CreatedByName = x.CreatedBy?.FullName ?? ""
            })
            .ToList();
    }

    // GetActivityByIdAsync - تجيب نشاط واحد مع كل أسئلته وخياراته
    public async Task<ActivityResponse?> GetActivityByIdAsync(
        Guid id,
        ActivityType type,
        CancellationToken cancellationToken = default)
    {
        var activity = await _context.Activities
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id && x.Type == type && !x.IsDeleted,
                cancellationToken);

        if (activity == null)
            return null;

        return MapToAdminResponse(activity);
    }
    public async Task<List<CategoryResponse>> GetActivityCategoriesAsync(
        ActivityType type,
        CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .Select(category => new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Count = _context.Activities.Count(activity =>
                    activity.CategoryId == category.Id &&
                    activity.Type == type &&
                    !activity.IsDeleted)
            })
            .Where(x => x.Count > 0)
            .ToListAsync(cancellationToken);
    }

    public async Task<ActivityResponse> CreateActivityAsync(
        CreateActivityContentRequest request,
        ActivityType type,
        Guid adminId,
        CancellationToken cancellationToken = default)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(x => x.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
            throw new KeyNotFoundException("التصنيف غير موجود.");

        var admin = await _userManager.FindByIdAsync(adminId.ToString());
        if (admin == null)
            throw new KeyNotFoundException("Admin not found.");

        var roles = await _userManager.GetRolesAsync(admin);
        if (!roles.Contains("Admin"))
            throw new UnauthorizedAccessException("الادمن فقط بامكانه اضافة نشاط.");

        var activity = new Activity
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Slug = request.Slug,
            Type = type,
            CategoryId = request.CategoryId,
            QuestionCount = request.Questions.Count,
            CreatedById = adminId,
            IsDeleted = false
        };

        var questions = BuildQuestions(
            activity.Id,
            request.Questions);

        foreach (var q in questions)
            activity.Questions.Add(q);

        await _context.Activities.AddAsync(activity, cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new Exception(ex.InnerException?.Message ?? ex.Message);
        }

        return await GetActivityByIdAsync(activity.Id, type, cancellationToken)
            ?? throw new Exception("Failed to retrieve created activity.");
    }

    public async Task<ActivityQuestionResponse?> UpdateQuestionAsync(
        Guid questionId,
        UpdateQuestionRequest request,
        CancellationToken cancellationToken = default)
    {
        var question = await _context.ActivityQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken);

        if (question == null)
            return null;

        // تعديل النص لو انبعت (اختياري)
        if (!string.IsNullOrWhiteSpace(request.QuestionText))
            question.QuestionText = request.QuestionText;

        // تعديل الصورة لو انبعتت (اختياري)
        if (request.QuestionImageUrl != null)
            question.QuestionImageUrl = request.QuestionImageUrl;

        // تعديل الخيارات فقط لو فعلياً انبعتوا بالطلب
        if (request.Options != null && request.Options.Count > 0)
        {
            ValidateOptionsForType(request.Type, request.Options);

            _context.QuestionOptions.RemoveRange(question.Options);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var optionRequest in request.Options)
            {
                _context.QuestionOptions.Add(new QuestionOption
                {
                    Id = Guid.NewGuid(),
                    QuestionId = question.Id,
                    OptionText = optionRequest.OptionText,
                    OptionImageUrl = optionRequest.OptionImageUrl,
                    IsCorrect = optionRequest.IsCorrect,
                    CorrectOrder = optionRequest.CorrectOrder,
                    PairKey = optionRequest.PairKey,
                    Order = optionRequest.Order
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        var updatedOptions = await _context.QuestionOptions
            .Where(o => o.QuestionId == question.Id)
            .OrderBy(o => o.Order)
            .ToListAsync(cancellationToken);

        return new ActivityQuestionResponse
        {
            Id = question.Id,
            QuestionText = question.QuestionText,
            QuestionImageUrl = question.QuestionImageUrl,
            Type = question.Type.ToString(),
            Order = question.Order,
            Options = updatedOptions.Select(o => new ActivityOptionResponse
            {
                Id = o.Id,
                OptionText = o.OptionText,
                OptionImageUrl = o.OptionImageUrl,
                IsCorrect = o.IsCorrect,
                CorrectOrder = o.CorrectOrder,
                PairKey = o.PairKey
            }).ToList()
        };
    }
    public async Task<bool> DeleteActivityAsync(
        Guid id,
        ActivityType type,
        CancellationToken cancellationToken = default)
    {
        var activity = await _context.Activities
            .FirstOrDefaultAsync(
                x => x.Id == id && x.Type == type && !x.IsDeleted,
                cancellationToken);

        if (activity == null)
            return false;

        activity.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }


    //
    public async Task<PlayableActivityResponse?> GetPlayableActivityAsync(
  Guid id,
  CancellationToken cancellationToken = default)
    {
        var activity = await _context.Activities
            .Include(a => a.Questions)
                .ThenInclude(q => q.Options)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

        if (activity == null)
            return null;
        return new PlayableActivityResponse
        {
            Id = activity.Id,
            Title = activity.Title,
            Description = activity.Description,

            Questions = activity.Questions
        .OrderBy(q => q.Order)
        .Select(q => new PlayableQuestionResponse
        {
            Id = q.Id,
            QuestionText = q.QuestionText,
            QuestionImageUrl = q.QuestionImageUrl,
            Type = q.Type.ToString(),
            Order = q.Order,

            Options = q.Options.Select(o => new PlayableOptionResponse
            {
                Id = o.Id,
                OptionText = o.OptionText,
                OptionImageUrl = o.OptionImageUrl
            }).ToList()
        }).ToList()
        };
    }
    private static ActivityResponse MapToAdminResponse(Activity activity)
    {
        return new ActivityResponse
        {
            Id = activity.Id,
            Title = activity.Title,
            Description = activity.Description,
            Slug = activity.Slug,
            Type = activity.Type.ToString(),
            CategoryId = activity.CategoryId,
            CategoryName = activity.Category?.Name ?? "",
            QuestionCount = activity.QuestionCount ?? 0,
            CreatedById = activity.CreatedById,
            CreatedByName = activity.CreatedBy?.FullName ?? "",
            Questions = activity.Questions
    .OrderBy(q => q.Order)
    .Select(q => new ActivityQuestionResponse
    {
        Id = q.Id,
        QuestionText = q.QuestionText,
        QuestionImageUrl = q.QuestionImageUrl,
        Type = q.Type.ToString(),
        Order = q.Order,
        Options = q.Options.Select(o => new ActivityOptionResponse
        {
            Id = o.Id,
            OptionText = o.OptionText,
            OptionImageUrl = o.OptionImageUrl,
            IsCorrect = o.IsCorrect,
            CorrectOrder = o.CorrectOrder,
            PairKey = o.PairKey
        }).ToList()
    }).ToList()
        };
    }
    private static List<ActivityQuestion> BuildQuestions(
        Guid activityId,
        List<ActivityQuestionRequest> questionRequests)
    {
        if (questionRequests == null || questionRequests.Count == 0)
            throw new ArgumentException("يجب أن يحتوي النشاط على سؤال واحد على الأقل.");

        var questions = new List<ActivityQuestion>();
        int order = 1;

        foreach (var questionRequest in questionRequests)
        {
            if (questionRequest.Options == null || questionRequest.Options.Count == 0)
                throw new ArgumentException("يجب أن يحتوي كل سؤال على خيارات.");

            ValidateOptionsForType(questionRequest.Type, questionRequest.Options);

            var question = new ActivityQuestion
            {
                Id = Guid.NewGuid(),
                ActivityId = activityId,
                QuestionText = questionRequest.QuestionText,
                QuestionImageUrl = questionRequest.QuestionImageUrl,
                Type = questionRequest.Type,
                Order = order++
            };

            foreach (var optionRequest in questionRequest.Options)
            {
                question.Options.Add(new QuestionOption
                {
                    Id = Guid.NewGuid(),
                    QuestionId = question.Id,
                    OptionText = optionRequest.OptionText,
                    OptionImageUrl = optionRequest.OptionImageUrl,
                    IsCorrect = optionRequest.IsCorrect,
                    CorrectOrder = optionRequest.CorrectOrder,
                    PairKey = optionRequest.PairKey,
                    Order = optionRequest.Order
                });
            }

            questions.Add(question);
        }

        return questions;
    }

    private static void ValidateOptionsForType(
        QuestionType type,
        List<ActivityOptionRequest> options)
    {
        switch (type)
        {
            case QuestionType.SingleChoice:
                //options.Count(x => x.IsCorrect) → بيعد كم خيار عليه IsCorrect = true. الشرط: لازم يكون بالظبط1
                if (options.Count(x => x.IsCorrect) != 1)
                    throw new ArgumentException(
                        "سؤال الاختيار الوحيد يجب أن يحتوي على إجابة صحيحة واحدة بالضبط.");
                break;

            case QuestionType.MultiSelect:
                if (options.Count(x => x.IsCorrect) < 1)
                    throw new ArgumentException(
                        "سؤال الاختيار المتعدد يجب أن يحتوي على إجابة صحيحة واحدة على الأقل.");
                break;

            case QuestionType.Sequence:
                // اذا الادمن نسي يحط لاي خيار ترتيب رح يعطيه ايرور واذا كرر نفس الترتيب برضه رح يعطيه ايرور
                if (options.Any(x => x.CorrectOrder == null))
                    throw new ArgumentException(
                        "كل خيارات سؤال الترتيب يجب أن يكون لها ترتيب صحيح محدد.");
                if (options.Select(x => x.CorrectOrder).Distinct().Count() != options.Count)
                    throw new ArgumentException(
                        "لا يمكن تكرار نفس الترتيب لأكثر من خيار.");
                break;

            case QuestionType.Matching:
                if (options.Any(x => string.IsNullOrWhiteSpace(x.PairKey)))
                    throw new ArgumentException(
                        "كل خيارات سؤال المطابقة يجب أن يكون لها مفتاح زوج (PairKey).");

                var groupedByPair = options.GroupBy(x => x.PairKey);
                if (groupedByPair.Any(g => g.Count() != 2))
                    throw new ArgumentException(
                        "كل زوج بسؤال المطابقة يجب أن يحتوي على خيارين بالضبط.");
                break;
        }
    }
}