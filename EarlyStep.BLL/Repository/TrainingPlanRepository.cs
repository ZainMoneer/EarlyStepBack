using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;
using EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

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
        // 1. Get training plan for the assigned specialist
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

        var activeActivities = plan.Activities
            .Where(x => !x.Activity.IsDeleted)
            .OrderBy(x => x.Order)
            .ToList();

        var totalActivities = activeActivities.Count;

        var completedActivities = activeActivities
            .Count(x => x.IsCompleted);

        var progress = totalActivities == 0
            ? 0
            : (int)Math.Round(
                completedActivities * 100.0 / totalActivities,
                MidpointRounding.AwayFromZero);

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

            Progress = progress,

            Activities = activeActivities
                .Select(x => new TrainingPlanActivityResponse
                    {
                    trainingPlanActivityId = x.Id,

                    ActivityId = x.ActivityId,
                    Title = x.Activity.Title,
                    Description = x.Activity.Description,
                    IconUrl = x.Activity.IconUrl,
                    Slug = x.Activity.Slug,
                    Type = x.Activity.Type,

                    Order = x.Order,
                    AssignedAt = x.AssignedAt,

                    Score = x.Score,
                    CorrectAnswers = x.CorrectAnswers,
                    WrongAnswers = x.WrongAnswers,

                    IsCompleted = x.IsCompleted,
                    CompletedAt = x.CompletedAt
                    })
                .ToList()
            };
        }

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

                Slug = x.Slug,

                IsAssigned = assignedActivityIds.Contains(x.Id)
                })
            .ToListAsync(cancellationToken);

        return activities;
        }


    private static readonly System.Text.RegularExpressions.Regex GameSlugPattern =
        new("^[a-z0-9]+(-[a-z0-9]+)*$");

    // نشاط اللعبة لقالب جاهز: الموجود بنفس الـ Slug، أو نشاط جديد بتصنيف بنفس الاسم
    private async Task<Guid?> EnsureGameTemplateActivityAsync(
        Guid specialistId,
        AssignActivityToChildRequest request,
        CancellationToken cancellationToken)
        {
        var slug = request.GameSlug!.Trim();
        var title = request.GameTitle?.Trim() ?? string.Empty;
        var categoryName = request.CategoryName?.Trim() ?? string.Empty;
        var description = request.GameDescription?.Trim();

        if (slug.Length > 100 ||
            !GameSlugPattern.IsMatch(slug) ||
            title.Length == 0 ||
            title.Length > 200 ||
            categoryName.Length == 0 ||
            categoryName.Length > 100 ||
            (description is not null && description.Length > 1000))
            return null;

        // الـ Slug فريد بكل الجدول (حتى المحذوف)
        var existing = await _context.Activities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);

        if (existing is not null)
            {
            if (existing.IsDeleted || existing.Type != ActivityType.ألعاب)
                return null;

            return existing.Id;
            }

        var category = await _context.Categories
            .FirstOrDefaultAsync(
                x => x.Name == categoryName && !x.IsDeleted,
                cancellationToken);

        if (category is null)
            {
            category = new Category
                {
                Id = Guid.NewGuid(),
                Name = categoryName
                };

            _context.Categories.Add(category);
            }

        var activity = new Activity
            {
            Id = Guid.NewGuid(),
            Title = title,
            Description = string.IsNullOrEmpty(description) ? null : description,
            Slug = slug,
            Type = ActivityType.ألعاب,
            CategoryId = category.Id,
            QuestionCount = 0,
            CreatedById = specialistId,
            IsDeleted = false
            };

        _context.Activities.Add(activity);

        await _context.SaveChangesAsync(cancellationToken);

        return activity.Id;
        }

    public async Task<TrainingPlanActivityResponse?>
        AssignActivityToChildAsync(
            Guid specialistId,
            Guid childId,
            AssignActivityToChildRequest request,
            CancellationToken cancellationToken = default)
        {
        // 1. Get child and verify specialist assignment
        var child = await _context.Children
            .FirstOrDefaultAsync(
                x =>
                    x.Id == childId &&
                    x.SpecialistId == specialistId,
                cancellationToken);

        if (child is null)
            return null;

        // 2a. قالب لعبة جاهز: نستخدم نشاطه أو نعمله
        if (request.ActivityId == Guid.Empty &&
            !string.IsNullOrWhiteSpace(request.GameSlug))
            {
            // نفس شرط المعلم قبل ما نعمل أي نشاط جديد
            if (child.TeacherId is null &&
                !await _context.TrainingPlans.AnyAsync(
                    x => x.ChildId == childId && x.SpecialistId == specialistId,
                    cancellationToken))
                {
                throw new InvalidOperationException(
                    "يجب تعيين معلم للطفل قبل إنشاء الخطة التدريبية.");
                }

            var templateActivityId = await EnsureGameTemplateActivityAsync(
                specialistId,
                request,
                cancellationToken);

            if (templateActivityId is null)
                return null;

            request.ActivityId = templateActivityId.Value;
            }

        // 2. Validate activity
        var activity = await _context.Activities
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x =>
                    x.Id == request.ActivityId &&
                    !x.IsDeleted,
                cancellationToken);

        if (activity is null)
            return null;

        // 3. Check existing training plan
        var existingPlan = await _context.TrainingPlans
            .FirstOrDefaultAsync(
                x =>
                    x.ChildId == childId &&
                    x.SpecialistId == specialistId,
                cancellationToken);

        // 4. Prevent assigning the same activity twice
        var alreadyAssigned = existingPlan is not null &&
            await _context.TrainingPlanActivities.AnyAsync(
                x =>
                    x.TrainingPlanId == existingPlan.Id &&
                    x.ActivityId == request.ActivityId,
                cancellationToken);

        if (alreadyAssigned)
            return null;

        // 5. Create training plan if it doesn't exist
        if (existingPlan is null)
            {
            // Teacher must be assigned before creating a plan
            if (child.TeacherId is null)
                {
                throw new InvalidOperationException(
                    "يجب تعيين معلم للطفل قبل إنشاء الخطة التدريبية.");
                }

            existingPlan = new TrainingPlan
                {
                Id = Guid.NewGuid(),
                ChildId = childId,
                SpecialistId = specialistId,
                TeacherId = child.TeacherId.Value,
                Status = TrainingPlanStatus.Active
                };

            await _context.TrainingPlans.AddAsync(
                existingPlan,
                cancellationToken);
            }
        else
            {
            // Reactivate completed plan when adding a new activity
            if (existingPlan.Status == TrainingPlanStatus.Completed)
                {
                existingPlan.Status = TrainingPlanStatus.Active;
                }
            }

        // 6. Calculate activity order
        var lastOrder = await _context.TrainingPlanActivities
            .Where(x => x.TrainingPlanId == existingPlan.Id)
            .Select(x => (int?)x.Order)
            .MaxAsync(cancellationToken) ?? 0;

        // 7. Create new plan activity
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

        // 8. Save changes
        await _context.SaveChangesAsync(cancellationToken);

        // 9. Return activity response
        return new TrainingPlanActivityResponse
            {
            trainingPlanActivityId = planActivity.Id,

            ActivityId = activity.Id,
            Title = activity.Title,
            Description = activity.Description,
            IconUrl = activity.IconUrl,
            Slug = activity.Slug,
            Type = activity.Type,

            Order = planActivity.Order,
            AssignedAt = planActivity.AssignedAt,

            Score = planActivity.Score,
            CorrectAnswers = planActivity.CorrectAnswers,
            WrongAnswers = planActivity.WrongAnswers,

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
                Description = x.Activity.Description,
                Slug = x.Activity.Slug,
                CategoryName = x.Activity.Category.Name,
                Type = x.Activity.Type,

                IsCompleted = x.IsCompleted
                })
            .ToListAsync(cancellationToken);
        }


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
            Slug = planActivity.Activity.Slug,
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

    public async Task<bool> CompleteGameAsync(
        Guid parentId,
        Guid childId,
        Guid planActivityId,
        CompleteGameRequest request,
        CancellationToken cancellationToken = default)
        {
        var planActivity = await _context.TrainingPlanActivities
            .Include(x => x.TrainingPlan)
            .Include(x => x.Activity)
            .FirstOrDefaultAsync(
                x =>
                    x.Id == planActivityId &&
                    x.TrainingPlan.ChildId == childId &&
                    x.TrainingPlan.Child.ParentId == parentId &&
                    x.Activity.Type == ActivityType.ألعاب &&
                    !x.Activity.IsDeleted,
                cancellationToken);

        if (planActivity is null)
            return false;

        if (planActivity.IsCompleted)
            throw new InvalidOperationException(
                "تم إرسال نتيجة هذا النشاط مسبقًا.");

        var total = request?.TotalCount;
        var correct = request?.CorrectCount;

        if (total is < 0 or > 1000 ||
            correct is < 0 ||
            request?.Score is < 0 or > 100 ||
            (correct.HasValue && total.HasValue && correct > total) ||
            request?.DurationSeconds is < 0 or > 86400)
            throw new ArgumentException("نتيجة اللعبة غير صحيحة.");

        var answers = request?.Answers ?? new List<GameRoundAnswerDto>();
        if (answers.Count > 200 ||
            answers.Any(a =>
                a is null ||
                string.IsNullOrWhiteSpace(a.Prompt) ||
                a.Prompt.Length > 500 ||
                a.ChildAnswer?.Length > 500 ||
                a.CorrectAnswer?.Length > 500 ||
                a.Attempts is < 0 or > 1000))
            throw new ArgumentException("إجابات اللعبة غير صحيحة.");

        planActivity.DurationSeconds = request?.DurationSeconds;
        planActivity.GameAnswersJson = answers.Count == 0
            ? null
            : JsonSerializer.Serialize(answers.Select(a => new GameRoundAnswerDto
                {
                Prompt = a.Prompt.Trim(),
                ChildAnswer = a.ChildAnswer?.Trim(),
                CorrectAnswer = a.CorrectAnswer?.Trim(),
                IsCorrect = a.IsCorrect,
                Attempts = a.Attempts
                }));

        if (correct.HasValue && total is > 0)
            {
            planActivity.CorrectAnswers = correct.Value;
            planActivity.WrongAnswers = total.Value - correct.Value;
            planActivity.Score = request?.Score ?? (int)Math.Round(
                correct.Value * 100.0 / total.Value,
                MidpointRounding.AwayFromZero);
            }
        else
            {
            // لعبة بدون عدّ: النسبة من شاشة النهاية، أو 100% لإنهائها
            planActivity.Score = request?.Score ?? 100;
            }

        planActivity.IsCompleted = true;
        planActivity.CompletedAt = DateTime.UtcNow;

        var allOtherActivitiesCompleted =
            await _context.TrainingPlanActivities
                .Where(x =>
                    x.TrainingPlanId == planActivity.TrainingPlanId &&
                    x.Id != planActivity.Id)
                .AllAsync(x => x.IsCompleted, cancellationToken);

        if (allOtherActivitiesCompleted)
            planActivity.TrainingPlan.Status = TrainingPlanStatus.Completed;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<bool> SubmitActivityAnswersAsync(
        Guid childId,
        Guid planActivityId,
        SubmitActivityAnswersRequest request,
        CancellationToken cancellationToken = default)
        {
        // ==========================================
        // 1. Get assigned activity with questions
        // ==========================================

        var planActivity = await _context.TrainingPlanActivities
            .Include(x => x.TrainingPlan)
            .Include(x => x.Activity)
                .ThenInclude(a => a.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(
                x =>
                    x.Id == planActivityId &&
                    x.TrainingPlan.ChildId == childId &&
                    !x.Activity.IsDeleted,
                cancellationToken);

        if (planActivity is null)
            return false;

        if (planActivity.IsCompleted)
            {
            throw new InvalidOperationException(
                "تم إرسال نتيجة هذا النشاط مسبقًا.");
            }


        // ==========================================
        // 2. Get active questions
        // ==========================================

        var questions = planActivity.Activity.Questions
            .Where(q => !q.IsDeleted)
            .OrderBy(q => q.Order)
            .ToList();

        if (questions.Count == 0)
            throw new InvalidOperationException(
                "Activity has no questions.");


        // ==========================================
        // 3. Validate request
        // ==========================================

        if (request is null ||
            request.Answers is null ||
            request.Answers.Count != questions.Count)
            {
            throw new ArgumentException(
                "All activity questions must be answered.");
            }



        var questionIds = questions
            .Select(q => q.Id)
            .ToHashSet();

        if (request.Answers.Any(a =>
                a is null ||
                !questionIds.Contains(a.QuestionId)) ||
            request.Answers
                .Select(a => a.QuestionId)
                .Distinct()
                .Count() != request.Answers.Count)
            {
            throw new ArgumentException(
                "Invalid or duplicate question IDs.");
            }


        // ==========================================
        // 4. Prepare result variables
        // ==========================================

        int correctAnswers = 0;
        int wrongAnswers = 0;

        var savedAnswers = new List<TrainingPlanQuestionAnswer>();

        var answersByQuestionId = request.Answers
            .ToDictionary(a => a.QuestionId);


        // ==========================================
        // 5. Grade all questions
        // ==========================================

        foreach (var question in questions)
            {
            var answer = answersByQuestionId[question.Id];

            var options = question.Options
                .Where(o => !o.IsDeleted)
                .ToList();

            if (options.Count == 0)
                {
                throw new InvalidOperationException(
                    $"Question {question.Id} has no options.");
                }

            bool isCorrect;
            List<Guid> selectedOptionIds;

            switch (question.Type)
                {
                // ==================================
                // SingleChoice
                // ==================================

                case QuestionType.SingleChoice:
                        {
                        if (!answer.SelectedOptionId.HasValue ||
                            answer.SelectedOptionIds is not null ||
                            answer.OrderedOptionIds is not null)
                            {
                            throw new ArgumentException(
                                $"Invalid SingleChoice answer for question {question.Id}.");
                            }

                        var selectedOption = options
                            .FirstOrDefault(o =>
                                o.Id == answer.SelectedOptionId.Value);

                        if (selectedOption is null)
                            {
                            throw new ArgumentException(
                                $"Invalid selected option for question {question.Id}.");
                            }

                        isCorrect = selectedOption.IsCorrect;

                        selectedOptionIds = new List<Guid>
                {
                    selectedOption.Id
                };

                        break;
                        }


                // ==================================
                // MultiSelect
                // ==================================

                case QuestionType.MultiSelect:
                        {
                        if (answer.SelectedOptionId.HasValue ||
                            answer.OrderedOptionIds is not null ||
                            answer.SelectedOptionIds is null ||
                            answer.SelectedOptionIds.Count == 0)
                            {
                            throw new ArgumentException(
                                $"Invalid MultiSelect answer for question {question.Id}.");
                            }

                        selectedOptionIds = answer.SelectedOptionIds;

                        // Prevent duplicate selections
                        if (selectedOptionIds.Distinct().Count()
                            != selectedOptionIds.Count)
                            {
                            throw new ArgumentException(
                                $"Duplicate options for question {question.Id}.");
                            }

                        var validIds = options
                            .Select(o => o.Id)
                            .ToHashSet();

                        if (selectedOptionIds.Any(id =>
                            !validIds.Contains(id)))
                            {
                            throw new ArgumentException(
                                $"Invalid selected option for question {question.Id}.");
                            }

                        var correctIds = options
                            .Where(o => o.IsCorrect)
                            .Select(o => o.Id)
                            .ToHashSet();

                        if (correctIds.Count == 0)
                            {
                            throw new InvalidOperationException(
                                $"MultiSelect question {question.Id} has no correct options.");
                            }

                        // All-or-nothing grading:
                        // The selected options must exactly match
                        // all correct options.
                        isCorrect = selectedOptionIds
                            .ToHashSet()
                            .SetEquals(correctIds);

                        break;
                        }


                // ==================================
                // Sequence
                // ==================================

                case QuestionType.Sequence:
                        {
                        if (answer.SelectedOptionId.HasValue ||
                            answer.SelectedOptionIds is not null ||
                            answer.OrderedOptionIds is null)
                            {
                            throw new ArgumentException(
                                $"Invalid Sequence answer for question {question.Id}.");
                            }

                        selectedOptionIds = answer.OrderedOptionIds;

                        // Every option must appear exactly once
                        if (selectedOptionIds.Count != options.Count ||
                            selectedOptionIds.Distinct().Count()
                                != options.Count)
                            {
                            throw new ArgumentException(
                                $"All Sequence options must be submitted once for question {question.Id}.");
                            }

                        var validIds = options
                            .Select(o => o.Id)
                            .ToHashSet();

                        if (selectedOptionIds.Any(id =>
                            !validIds.Contains(id)))
                            {
                            throw new ArgumentException(
                                $"Invalid Sequence option for question {question.Id}.");
                            }

                        // Validate CorrectOrder configuration
                        if (options.Any(o => !o.CorrectOrder.HasValue) ||
                            options.Select(o => o.CorrectOrder)
                                .Distinct()
                                .Count() != options.Count)
                            {
                            throw new InvalidOperationException(
                                $"Invalid CorrectOrder configuration for question {question.Id}.");
                            }

                        // Build the correct sequence
                        var correctOrder = options
                            .OrderBy(o => o.CorrectOrder)
                            .Select(o => o.Id)
                            .ToList();

                        // Order must match exactly
                        isCorrect = selectedOptionIds
                            .SequenceEqual(correctOrder);

                        break;
                        }


                // ==================================
                // Unsupported question types
                // ==================================

                default:
                    throw new NotSupportedException(
                        $"Unsupported question type: {question.Type}");
                }


            // ======================================
            // 6. Update correct and wrong counts
            // ======================================

            if (isCorrect)
                correctAnswers++;
            else
                wrongAnswers++;


            // ======================================
            // 7. Prepare child's answer for saving
            // ======================================

            savedAnswers.Add(new TrainingPlanQuestionAnswer
                {
                Id = Guid.NewGuid(),

                TrainingPlanActivityId = planActivity.Id,

                QuestionId = question.Id,

                SelectedOptionIdsJson =
                    JsonSerializer.Serialize(selectedOptionIds),

                IsCorrect = isCorrect,

                AnsweredAt = DateTime.UtcNow
                });
            }

        // 8. Calculate activity score
        var accuracy = Math.Round(
            correctAnswers * 100.0 / questions.Count,
            2);

        planActivity.Score = (int)Math.Round(
            accuracy,
            MidpointRounding.AwayFromZero);

        // 9. Update TrainingPlanActivity
        planActivity.CorrectAnswers = correctAnswers;
        planActivity.WrongAnswers = wrongAnswers;

        planActivity.IsCompleted = true;
        planActivity.CompletedAt = DateTime.UtcNow;


        // ==========================================
        // 10. Check if entire plan is completed
        // ==========================================

        var allOtherActivitiesCompleted =
            await _context.TrainingPlanActivities
                .Where(x =>
                    x.TrainingPlanId == planActivity.TrainingPlanId &&
                    x.Id != planActivity.Id)
                .AllAsync(
                    x => x.IsCompleted,
                    cancellationToken);

        if (allOtherActivitiesCompleted)
            {
            planActivity.TrainingPlan.Status =
                TrainingPlanStatus.Completed;
            }


        // ==========================================
        // 11. Save individual question answers
        // ==========================================

        _context.TrainingPlanQuestionAnswers
            .AddRange(savedAnswers);


        // ==========================================
        // 12. Save all changes
        // ==========================================

        await _context.SaveChangesAsync(
            cancellationToken);


        // ==========================================
        // 13. Return success only
        // ==========================================

        return true;
        }

    public async Task<TrainingActivityResultResponse?>
        GetTrainingActivityResultAsync(
            Guid childId,
            Guid planActivityId,
            Guid currentUserId,
            string currentUserRole,
            CancellationToken cancellationToken = default)
        {
        // 1. Verify access to the child
        var hasAccess = currentUserRole switch
            {
                "أخصائي/ة" => await _context.Children
                    .AnyAsync(c =>
                        c.Id == childId &&
                        c.SpecialistId == currentUserId,
                        cancellationToken),

                "معلم/ة" => await _context.Children
                    .AnyAsync(c =>
                        c.Id == childId &&
                        c.TeacherId == currentUserId,
                        cancellationToken),

                _ => false
                };

        if (!hasAccess)
            {
            throw new UnauthorizedAccessException(
                "You are not authorized to view this child's activity result.");
            }

        // 2. Get completed training plan activity
        var activity = await _context.TrainingPlanActivities
            .AsNoTracking()
            .Include(x => x.Activity)
                .ThenInclude(a => a.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(
                x =>
                    x.Id == planActivityId &&
                    x.TrainingPlan.ChildId == childId &&
                    x.IsCompleted,
                cancellationToken);

        if (activity is null)
            return null;

        // 3. Get saved answers
        var savedAnswers = await _context.TrainingPlanQuestionAnswers
            .AsNoTracking()
            .Where(x =>
                x.TrainingPlanActivityId == planActivityId)
            .ToListAsync(cancellationToken);

        // 4. Map question results
        var questionResults = new List<TrainingQuestionResultResponse>();

        foreach (var savedAnswer in savedAnswers)
            {
            var question = activity.Activity.Questions
                .FirstOrDefault(q =>
                    q.Id == savedAnswer.QuestionId);

            if (question is null)
                continue;

            var selectedIds = JsonSerializer.Deserialize<List<Guid>>(
                savedAnswer.SelectedOptionIdsJson) ?? [];

            var optionsById = question.Options
                .ToDictionary(o => o.Id);

            // Keep the same order submitted by the child
            var selectedOptions = selectedIds
                .Where(id => optionsById.ContainsKey(id))
                .Select(id =>
                {
                    var option = optionsById[id];

                    return new TrainingSelectedOptionResponse
                        {
                        Id = option.Id,
                        OptionText = option.OptionText,
                        OptionImageUrl = option.OptionImageUrl
                        };
                })
                .ToList();

            questionResults.Add(new TrainingQuestionResultResponse
                {
                QuestionId = question.Id,
                QuestionText = question.QuestionText,
                QuestionImageUrl = question.QuestionImageUrl,
                Type = question.Type,
                SelectedOptions = selectedOptions,
                IsCorrect = savedAnswer.IsCorrect
                });
            }

        // 5. Return complete activity result
        return new TrainingActivityResultResponse
            {
            TrainingPlanActivityId = activity.Id,

            // Added activity details
            ActivityId = activity.ActivityId,
            Title = activity.Activity.Title,
            Description = activity.Activity.Description,
            IconUrl = activity.Activity.IconUrl,
            Type = activity.Activity.Type,

            Order = activity.Order,
            AssignedAt = activity.AssignedAt,

            Score = activity.Score,

            // الألعاب بدون عدّ ليس لها أرقام: 0 بدل الخطأ
            CorrectAnswers = activity.CorrectAnswers ?? 0,
            WrongAnswers = activity.WrongAnswers ?? 0,

            IsCompleted = activity.IsCompleted,
            CompletedAt = activity.CompletedAt,

            Questions = questionResults
                .OrderBy(q => activity.Activity.Questions
                    .First(x => x.Id == q.QuestionId).Order)
                .ToList(),

            DurationSeconds = activity.DurationSeconds,
            GameAnswers = ReadGameAnswers(activity.GameAnswersJson)
            };
        }

    private static List<GameRoundAnswerDto> ReadGameAnswers(string? json)
        {
        if (string.IsNullOrWhiteSpace(json))
            return new List<GameRoundAnswerDto>();
        try
            {
            return JsonSerializer.Deserialize<List<GameRoundAnswerDto>>(json)
                ?? new List<GameRoundAnswerDto>();
            }
        catch (JsonException)
            {
            return new List<GameRoundAnswerDto>();
            }
        }

    }
