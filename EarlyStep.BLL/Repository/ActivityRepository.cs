using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.AdminRequests;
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

    public async Task<List<AdminActivityResponse>> GetGamesAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
        {
        var query = _context.Activities
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .Where(x =>
                x.Type == ActivityType.ألعاب &&
                !x.IsDeleted);

        if (categoryId.HasValue)
            {
            query = query.Where(x =>
                x.CategoryId == categoryId.Value);
            }

        var games = await query
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return games
            .Select(x => new AdminActivityResponse
                {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Slug = x.Slug,
                Type = x.Type.ToString(),
                CategoryId = x.CategoryId,

                CategoryName = x.Category != null
                    ? x.Category.Name
                    : "",

                CreatedById = x.CreatedById,

                CreatedByName = x.CreatedBy != null
                    ? x.CreatedBy.FullName
                    : ""
                })
            .ToList();
        }


    public async Task<AdminActivityResponse?> GetGameByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        {
        var game = await _context.Activities
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x =>
                    x.Id == id &&
                    x.Type == ActivityType.ألعاب &&
                    !x.IsDeleted,
                cancellationToken);


        if (game == null)
            return null;


        return new AdminActivityResponse
            {
            Id = game.Id,

            Title = game.Title,

            Description = game.Description,

            Slug = game.Slug,

            Type = game.Type.ToString(),

            CategoryId = game.CategoryId,

            CategoryName = game.Category != null
                ? game.Category.Name
                : "",

            CreatedById = game.CreatedById,

            CreatedByName = game.CreatedBy != null
                ? game.CreatedBy.FullName
                : ""
            };
        }

    public async Task<List<CategoryResponse>> GetGameCategoriesAsync(
    CancellationToken cancellationToken = default)
        {
        return await _context.Categories
            .Select(category => new CategoryResponse
                {
                Id = category.Id,
                Name = category.Name,

                Count = _context.Activities.Count(activity =>
                    activity.CategoryId == category.Id &&
                    activity.Type == ActivityType.ألعاب &&
                    !activity.IsDeleted)
                })
            .Where(x => x.Count > 0)
            .ToListAsync(cancellationToken);
        }

    public async Task<AdminActivityResponse> CreateGameAsync(
        ActivityRequest request,
        Guid adminId,
        CancellationToken cancellationToken = default)
        {
        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);


        if (!categoryExists)
            {
            throw new KeyNotFoundException(
                "Category not found.");
            }


        var admin = await _userManager
            .FindByIdAsync(
                adminId.ToString());


        if (admin == null)
            {
            throw new KeyNotFoundException(
                "Admin not found.");
            }


        var roles = await _userManager
            .GetRolesAsync(admin);


        if (!roles.Contains("Admin"))
            {
            throw new UnauthorizedAccessException(
                "Only Admin can create games.");
            }


        var game = new Activity
            {
            Id = Guid.NewGuid(),

            Title = request.Title,

            Description = request.Description,

            Slug = request.Slug,

            Type = ActivityType.ألعاب,

            CategoryId = request.CategoryId,

            CreatedById = adminId,

            IsDeleted = false
            };


        await _context.Activities.AddAsync(
            game,
            cancellationToken);


        await _context.SaveChangesAsync(
            cancellationToken);


        return await GetGameByIdAsync(
            game.Id,
            cancellationToken)
            ?? throw new Exception(
                "Failed to retrieve created game.");
        }

    public async Task<AdminActivityResponse?> UpdateGameAsync(
        Guid id,
        ActivityRequest request,
        CancellationToken cancellationToken = default)
        {
        var game = await _context.Activities
            .FirstOrDefaultAsync(
                x =>
                    x.Id == id &&
                    x.Type == ActivityType.ألعاب &&
                    !x.IsDeleted,
                cancellationToken);


        if (game == null)
            return null;


        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);


        if (!categoryExists)
            {
            throw new KeyNotFoundException(
                "Category not found.");
            }


        game.Title = request.Title;

        game.Description = request.Description;

        game.Slug = request.Slug;

        game.CategoryId = request.CategoryId;



        await _context.SaveChangesAsync(
            cancellationToken);


        return await GetGameByIdAsync(
            game.Id,
            cancellationToken);
        }



    public async Task<bool> DeleteGameAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        {
        var game = await _context.Activities
            .FirstOrDefaultAsync(
                x =>
                    x.Id == id &&
                    x.Type == ActivityType.ألعاب &&
                    !x.IsDeleted,
                cancellationToken);


        if (game == null)
            return false;


        game.IsDeleted = true;


        await _context.SaveChangesAsync(
            cancellationToken);


        return true;
        }

    public async Task<List<TestResponse>> GetTestsAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
        {
        var query = _context.Activities
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .Where(x =>
                x.Type == ActivityType.اختبارات &&
                !x.IsDeleted);

        if (categoryId.HasValue)
            {
            query = query.Where(x =>
                x.CategoryId == categoryId.Value);
            }

        var tests = await query
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return tests
            .Select(x => new TestResponse
                {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Slug = x.Slug,

                CategoryId = x.CategoryId,

                CategoryName = x.Category != null
                    ? x.Category.Name
                    : "",

                QuestionCount = (int)x.QuestionCount,

                CreatedById = x.CreatedById,

                CreatedByName = x.CreatedBy != null
                    ? x.CreatedBy.FullName
                    : ""
                })
            .ToList();
        }

    public async Task<TestResponse?> GetTestByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        {
        var test = await _context.Activities
            .Include(x => x.Category)
            .Include(x => x.CreatedBy)
            .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x =>
                    x.Id == id &&
                    x.Type == ActivityType.اختبارات &&
                    !x.IsDeleted,
                cancellationToken);


        if (test == null)
            return null;


        return new TestResponse
            {
            Id = test.Id,

            Title = test.Title,

            Description = test.Description,

            Slug = test.Slug,

            CategoryId = test.CategoryId,

            CategoryName = test.Category != null
                ? test.Category.Name
                : "",

            QuestionCount = (int)test.QuestionCount,

            CreatedById = test.CreatedById,

            CreatedByName = test.CreatedBy != null
                ? test.CreatedBy.FullName
                : "",

            Questions = test.Questions
                .Select(q => new TestQuestionResponse
                    {
                    Id = q.Id,

                    QuestionText =
                        q.QuestionText,

                    Options = q.Options
                        .Select(o => new TestOptionResponse
                            {
                            Id = o.Id,

                            OptionText =
                                o.OptionText,

                            IsCorrect =
                                o.IsCorrect
                            })
                        .ToList()
                    })
                .ToList()
            };
        }
    public async Task<List<CategoryResponse>> GetTestCategoriesAsync(
    CancellationToken cancellationToken = default)
        {
        return await _context.Categories
            .Select(category => new CategoryResponse
                {
                Id = category.Id,
                Name = category.Name,

                Count = _context.Activities.Count(activity =>
                    activity.CategoryId == category.Id &&
                    activity.Type == ActivityType.اختبارات &&
                    !activity.IsDeleted)
                })
            .Where(x => x.Count > 0)
            .ToListAsync(cancellationToken);
        }


    public async Task<TestResponse> CreateTestAsync(
        CreateTestRequest request,
        Guid adminId,
        CancellationToken cancellationToken = default)
        {
        if (request.Questions == null ||
            request.Questions.Count == 0)
            {
            throw new ArgumentException(
                "Test must contain at least one question.");
            }


        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);


        if (!categoryExists)
            {
            throw new KeyNotFoundException(
                "Category not found.");
            }


        var admin = await _userManager
            .FindByIdAsync(
                adminId.ToString());


        if (admin == null)
            {
            throw new KeyNotFoundException(
                "Admin not found.");
            }


        var roles = await _userManager
            .GetRolesAsync(admin);


        if (!roles.Contains("Admin"))
            {
            throw new UnauthorizedAccessException(
                "Only Admin can create tests.");
            }


        var test = new Activity
            {
            Id = Guid.NewGuid(),

            Title = request.Title,

            Description = request.Description,

            Slug = request.Slug,

            Type = ActivityType.اختبارات,

            CategoryId = request.CategoryId,

            QuestionCount = request.Questions.Count,

            CreatedById = adminId,

            IsDeleted = false
            };


        foreach (var questionRequest in request.Questions)
            {
            if (questionRequest.Options == null ||
                questionRequest.Options.Count == 0)
                {
                throw new ArgumentException(
                    "Every question must contain options.");
                }

            var correctAnswers = questionRequest.Options
                .Count(x => x.IsCorrect);

            if (correctAnswers != 1)
                {
                throw new ArgumentException(
                    "Every question must have exactly one correct answer.");
                }

            var question = new ActivityQuestion
                {
                Id = Guid.NewGuid(),

                ActivityId = test.Id,

                QuestionText = questionRequest.QuestionText
                };

            foreach (var optionRequest in questionRequest.Options)
                {
                var option = new ActivityOption
                    {
                    Id = Guid.NewGuid(),

                    QuestionId = question.Id,

                    OptionText = optionRequest.OptionText,

                    IsCorrect = optionRequest.IsCorrect
                    };

                question.Options.Add(option);
                }

            test.Questions.Add(question);
            }

        await _context.Activities.AddAsync(
            test,
            cancellationToken);

        try
            {
            await _context.SaveChangesAsync(cancellationToken);
            }
        catch (DbUpdateException ex)
            {
            var innerMessage = ex.InnerException?.Message
                               ?? ex.Message;

            throw new Exception(innerMessage);
            }

        return await GetTestByIdAsync(
            test.Id,
            cancellationToken)
            ?? throw new Exception(
                "Failed to retrieve created test.");
        }


    public async Task<TestResponse?> UpdateTestAsync(
        Guid id,
        CreateTestRequest request,
        CancellationToken cancellationToken = default)
        {
        var test = await _context.Activities
            .Include(x => x.Questions)
                .ThenInclude(x => x.Options)
            .FirstOrDefaultAsync(
                x =>
                    x.Id == id &&
                    x.Type == ActivityType.اختبارات &&
                    !x.IsDeleted,
                cancellationToken);


        if (test == null)
            return null;


        if (request.Questions == null ||
            request.Questions.Count == 0)
            {
            throw new ArgumentException(
                "Test must contain at least one question.");
            }


        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);


        if (!categoryExists)
            {
            throw new KeyNotFoundException(
                "Category not found.");
            }


        test.Title = request.Title;

        test.Description = request.Description;

        test.Slug = request.Slug;

        test.CategoryId = request.CategoryId;

        test.QuestionCount =
            request.Questions.Count;


        _context.ActivityQuestions
            .RemoveRange(test.Questions);


        foreach (var questionRequest in request.Questions)
            {
            if (questionRequest.Options == null ||
                questionRequest.Options.Count == 0)
                {
                throw new ArgumentException(
                    "Every question must contain options.");
                }


            var correctAnswers =
                questionRequest.Options
                    .Count(x => x.IsCorrect);


            if (correctAnswers != 1)
                {
                throw new ArgumentException(
                    "Every question must have exactly one correct answer.");
                }


            var question = new ActivityQuestion
                {
                Id = Guid.NewGuid(),

                ActivityId = test.Id,

                QuestionText =
                    questionRequest.QuestionText
                };


            foreach (var optionRequest in questionRequest.Options)
                {
                question.Options.Add(
                    new ActivityOption
                        {
                        Id = Guid.NewGuid(),

                        QuestionId = question.Id,

                        OptionText =
                            optionRequest.OptionText,

                        IsCorrect =
                            optionRequest.IsCorrect
                        });
                }


            await _context.ActivityQuestions
                .AddAsync(
                    question,
                    cancellationToken);
            }


        await _context.SaveChangesAsync(
            cancellationToken);


        return await GetTestByIdAsync(
            test.Id,
            cancellationToken);
        }

    public async Task<bool> DeleteTestAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        {
        var test = await _context.Activities
            .FirstOrDefaultAsync(
                x =>
                    x.Id == id &&
                    x.Type == ActivityType.اختبارات &&
                    !x.IsDeleted,
                cancellationToken);


        if (test == null)
            return false;


        test.IsDeleted = true;


        await _context.SaveChangesAsync(
            cancellationToken);


        return true;
        }

    }

