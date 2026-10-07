using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;
using EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

public class TrainingPlanRepository : ITrainingPlanRepository
    {
    private readonly ApplicationDbContext _context;

    public TrainingPlanRepository(ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<TrainingPlanResponse?> GetChildTrainingPlanAsync(
        Guid specialistId,
        Guid childId,
        CancellationToken cancellationToken = default)
        {
        var plan = await _context.TrainingPlans
            .AsNoTracking()
            .Include(x => x.Child)
            .Include(x => x.Specialist)
            .Include(x => x.Teacher)
            .Include(x => x.Activities)
                .ThenInclude(x => x.Activity)
            .FirstOrDefaultAsync(
                x =>
                    x.ChildId == childId &&
                    x.SpecialistId == specialistId,
                cancellationToken);

        if (plan is null)
            return null;

        return new TrainingPlanResponse
            {
            Id = plan.Id,

            ChildId = plan.ChildId,
            ChildName = plan.Child.FullName,

            SpecialistId = plan.SpecialistId,
            SpecialistName = plan.Specialist.FullName,

            TeacherId = plan.TeacherId,
            TeacherName = plan.Teacher is null
                ? null
                : plan.Teacher.FullName,

            Status = plan.Status,

            Activities = plan.Activities
                .Where(x => !x.Activity.IsDeleted)
                .OrderBy(x => x.Order)
                .Select(x => new TrainingPlanActivityResponse
                    {
                    trainingPlanActivityId = x.Id,

                    ActivityId = x.ActivityId,
                    Title = x.Activity.Title,
                    Description = x.Activity.Description,
                    IconUrl = x.Activity.IconUrl,
                    Type = x.Activity.Type,

                    Order = x.Order,
                    AssignedAt = x.AssignedAt,

                    CorrectAnswers = x.CorrectAnswers,
                    WrongAnswers = x.WrongAnswers,

                    IsCompleted = x.IsCompleted,
                    CompletedAt = x.CompletedAt
                    })
                .ToList()
            };
        }

    // =========================================================
    // Get Activities For Assignment Modal
    // =========================================================

    public async Task<List<AvailableActivityResponse>>
        GetAvailableActivitiesForChildAsync(
            Guid specialistId,
            Guid childId,
            ActivityType? type = null,
            CancellationToken cancellationToken = default)
        {
        var childBelongsToSpecialist = await _context.Children
            .AnyAsync(
                x =>
                    x.Id == childId &&
                    x.SpecialistId == specialistId,
                cancellationToken);

        if (!childBelongsToSpecialist)
            return [];

        var assignedActivityIds = await _context.TrainingPlanActivities
            .Where(x =>
                x.TrainingPlan.ChildId == childId &&
                x.TrainingPlan.SpecialistId == specialistId)
            .Select(x => x.ActivityId)
            .ToListAsync(cancellationToken);

        var query = _context.Activities
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => !x.IsDeleted);

        if (type.HasValue)
            {
            query = query.Where(x => x.Type == type.Value);
            }

        var activities = await query
            .OrderBy(x => x.Type)
            .ThenBy(x => x.Title)
            .Select(x => new AvailableActivityResponse
                {
                Id = x.Id,

                Title = x.Title,
                Description = x.Description,
                IconUrl = x.IconUrl,

                Type = x.Type,

                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,

                QuestionCount = x.QuestionCount,

                IsAssigned = assignedActivityIds.Contains(x.Id)
                })
            .ToListAsync(cancellationToken);

        return activities;
        }

    // =========================================================
    // Assign Activity To Child
    // =========================================================

    public async Task<TrainingPlanActivityResponse?>
        AssignActivityToChildAsync(
            Guid specialistId,
            Guid childId,
            AssignActivityToChildRequest request,
            CancellationToken cancellationToken = default)
        {
        var child = await _context.Children
            .FirstOrDefaultAsync(
                x =>
                    x.Id == childId &&
                    x.SpecialistId == specialistId,
                cancellationToken);

        if (child is null)
            return null;

        var activity = await _context.Activities
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x =>
                    x.Id == request.ActivityId &&
                    !x.IsDeleted,
                cancellationToken);

        if (activity is null)
            return null;

        var existingPlan = await _context.TrainingPlans
            .FirstOrDefaultAsync(
                x =>
                    x.ChildId == childId &&
                    x.SpecialistId == specialistId,
                cancellationToken);

        // منع تكرار نفس النشاط للطفل
        var alreadyAssigned = existingPlan is not null &&
            await _context.TrainingPlanActivities.AnyAsync(
                x =>
                    x.TrainingPlanId == existingPlan.Id &&
                    x.ActivityId == request.ActivityId,
                cancellationToken);

        if (alreadyAssigned)
            return null;

        // إنشاء خطة تلقائيًا إذا لم تكن موجودة
        if (existingPlan is null)
            {
            existingPlan = new TrainingPlan
                {
                Id = Guid.NewGuid(),

                ChildId = childId,
                SpecialistId = specialistId,

                // إذا TeacherId إجباري في المودل
                TeacherId = (Guid)child.TeacherId,

                Status = TrainingPlanStatus.Active
                };

            await _context.TrainingPlans.AddAsync(
                existingPlan,
                cancellationToken);
            }
        else
            {
            // إذا كانت الخطة مكتملة، نعيدها نشطة
            if (existingPlan.Status == TrainingPlanStatus.Completed)
                {
                existingPlan.Status = TrainingPlanStatus.Active;
                }
            }

        var lastOrder = await _context.TrainingPlanActivities
            .Where(x => x.TrainingPlanId == existingPlan.Id)
            .Select(x => (int?)x.Order)
            .MaxAsync(cancellationToken) ?? 0;

        var planActivity = new TrainingPlanActivity
            {
            Id = Guid.NewGuid(),

            TrainingPlanId = existingPlan.Id,
            ActivityId = activity.Id,

            Order = lastOrder + 1,
            AssignedAt = DateTime.UtcNow,

            IsCompleted = false
            };

        await _context.TrainingPlanActivities.AddAsync(
            planActivity,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new TrainingPlanActivityResponse
            {
            trainingPlanActivityId = planActivity.Id,

            ActivityId = activity.Id,

            Title = activity.Title,
            Description = activity.Description,
            IconUrl = activity.IconUrl,
            Type = activity.Type,

            Order = planActivity.Order,
            AssignedAt = planActivity.AssignedAt,

            IsCompleted = planActivity.IsCompleted,
            CompletedAt = planActivity.CompletedAt
            };
        }

    public async Task<bool> RemoveActivityFromTrainingPlanAsync(
        Guid specialistId,
        Guid childId,
        Guid activityId,
        CancellationToken cancellationToken = default)
        {
        var planActivity = await _context.TrainingPlanActivities
            .Include(x => x.TrainingPlan)
            .FirstOrDefaultAsync(
                x =>
                    x.ActivityId == activityId &&
                    x.TrainingPlan.ChildId == childId &&
                    x.TrainingPlan.SpecialistId == specialistId,
                cancellationToken);

        if (planActivity is null)
            return false;

        _context.TrainingPlanActivities.Remove(planActivity);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    // =========================================================
    // Child Activities Summary
    // =========================================================

    public async Task<ActivityTabsResponse>
        GetChildActivitiesSummaryAsync(
            Guid childId,
            CancellationToken cancellationToken = default)
        {
        var activities = _context.TrainingPlanActivities
            .Where(x =>
                x.TrainingPlan.ChildId == childId &&
                !x.Activity.IsDeleted);

        var gamesCount = await activities
            .CountAsync(
                x => x.Activity.Type == ActivityType.ألعاب,
                cancellationToken);

        var testsCount = await activities
            .CountAsync(
                x => x.Activity.Type == ActivityType.اختبارات,
                cancellationToken);

        return new ActivityTabsResponse
            {
            GamesCount = gamesCount,
            TestsCount = testsCount
            };
        }

    // =========================================================
    // Child Activities By Type
    // =========================================================

    public async Task<List<ChildActivityResponse>>
        GetChildActivitiesAsync(
            Guid childId,
            ActivityType type,
            CancellationToken cancellationToken = default)
        {
        return await _context.TrainingPlanActivities
            .AsNoTracking()
            .Where(x =>
                x.TrainingPlan.ChildId == childId &&
                x.Activity.Type == type &&
                !x.Activity.IsDeleted)
            .OrderBy(x => x.Order)
            .Select(x => new ChildActivityResponse
                {
                PlanActivityId = x.Id,

                ActivityId = x.ActivityId,

                Title = x.Activity.Title,
                IconUrl = x.Activity.IconUrl,
                Type = x.Activity.Type,

                IsCompleted = x.IsCompleted
                })
            .ToListAsync(cancellationToken);
        }

    // =========================================================
    // Child Activity Details
    // =========================================================
    public async Task<ChildActivityDetailsResponse?>
        GetChildActivityByIdAsync(
            Guid childId,
            Guid activityId,
            CancellationToken cancellationToken = default)
        {
        var planActivity = await _context.TrainingPlanActivities
            .AsNoTracking()
            .Include(x => x.Activity)
                .ThenInclude(x => x.Questions)
                    .ThenInclude(x => x.Options)
            .FirstOrDefaultAsync(
                x =>
                    x.ActivityId == activityId &&
                    x.TrainingPlan.ChildId == childId &&
                    !x.Activity.IsDeleted,
                cancellationToken);

        if (planActivity is null)
            return null;

        return new ChildActivityDetailsResponse
            {
            PlanActivityId = planActivity.Id,

            ActivityId = planActivity.ActivityId,

            Title = planActivity.Activity.Title,
            Description = planActivity.Activity.Description,
            IconUrl = planActivity.Activity.IconUrl,
            Type = planActivity.Activity.Type,

            IsCompleted = planActivity.IsCompleted,

            Questions = planActivity.Activity.Questions
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Order)
                .Select(question => new ChildActivityQuestionResponse
                    {
                    PlanQuestionId = Guid.Empty,
                    QuestionId = question.Id,

                    QuestionText = question.QuestionText,
                    QuestionImageUrl = question.QuestionImageUrl,

                    Type = question.Type,
                    Order = question.Order,

                    Options = question.Options
                        .Where(option => !option.IsDeleted)
                        .OrderBy(option => option.Order)
                        .Select(option => new ChildQuestionOptionResponse
                            {
                            Id = option.Id,

                            OptionText = option.OptionText,
                            OptionImageUrl = option.OptionImageUrl,

                            Order = option.Order,

                            // لا ترجع الإجابة الصحيحة للطفل
                            CorrectOrder = null
                            })
                        .ToList()
                    })
                .ToList()
            };
        }



    //public async Task<bool> SubmitAnswerAsync(
    //    Guid childId,
    //    Guid planActivityId,
    //    Guid planQuestionId,
    //    SubmitTrainingPlanAnswerRequest request,
    //    CancellationToken cancellationToken = default)
    //    {
    //    var planQuestion = await _context.TrainingPlanQuestions
    //        .Include(x => x.TrainingPlanActivity)
    //            .ThenInclude(x => x.TrainingPlan)
    //        .FirstOrDefaultAsync(
    //            x =>
    //                x.Id == planQuestionId &&
    //                x.TrainingPlanActivityId == planActivityId &&
    //                x.TrainingPlanActivity.TrainingPlan.ChildId == childId,
    //            cancellationToken);

    //    if (planQuestion is null)
    //        return false;

    //    if (planQuestion.TrainingPlanActivity.IsCompleted)
    //        return false;

    //    planQuestion.Answer = request.Answer;

    //    planQuestion.AnsweredAt = DateTime.UtcNow;

    //    await _context.SaveChangesAsync(cancellationToken);

    //    return true;
    //    }

    // =========================================================
    // Complete Activity
    // =========================================================

    //public async Task<bool> CompleteActivityAsync(
    //    Guid childId,
    //    Guid planActivityId,
    //    CancellationToken cancellationToken = default)
    //    {
    //    var planActivity = await _context.TrainingPlanActivities
    //        .Include(x => x.TrainingPlan)
    //        .Include(x => x.Questions)
    //        .FirstOrDefaultAsync(
    //            x =>
    //                x.Id == planActivityId &&
    //                x.TrainingPlan.ChildId == childId,
    //            cancellationToken);

    //    if (planActivity is null)
    //        return false;

    //    if (planActivity.IsCompleted)
    //        return true;

    //    var answeredQuestions = planActivity.Questions
    //        .Where(x => x.IsCorrect.HasValue)
    //        .ToList();

    //    var correctAnswers = answeredQuestions
    //        .Count(x => x.IsCorrect == true);

    //    var wrongAnswers = answeredQuestions
    //        .Count(x => x.IsCorrect == false);

    //    var totalAnswered = correctAnswers + wrongAnswers;

    //    planActivity.CorrectAnswers = correctAnswers;
    //    planActivity.WrongAnswers = wrongAnswers;

    //    planActivity.Accuracy = totalAnswered == 0
    //        ? 0
    //        : Math.Round(
    //            correctAnswers * 100.0 / totalAnswered,
    //            2);

    //    planActivity.ResponseTimeSeconds =
    //        planActivity.Questions
    //            .Where(x => x.ResponseTimeSeconds.HasValue)
    //            .Sum(x => x.ResponseTimeSeconds ?? 0);

    //    planActivity.IsCompleted = true;
    //    planActivity.CompletedAt = DateTime.UtcNow;

    //    var allActivitiesCompleted = await _context
    //        .TrainingPlanActivities
    //        .Where(x =>
    //            x.TrainingPlanId == planActivity.TrainingPlanId &&
    //            x.Id != planActivity.Id)
    //        .AllAsync(
    //            x => x.IsCompleted,
    //            cancellationToken);

    //    if (allActivitiesCompleted)
    //        {
    //        planActivity.TrainingPlan.Status =
    //            TrainingPlanStatus.Completed;
    //        }

    //    await _context.SaveChangesAsync(cancellationToken);

    //    return true;
    //    }
    }