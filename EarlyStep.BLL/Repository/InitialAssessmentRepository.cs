using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;
using EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

public class InitialAssessmentRepository : IInitialAssessmentRepository
    {
    private readonly ApplicationDbContext _context;

    public InitialAssessmentRepository(
        ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<InitialAssessmentCategoriesResponse>
    GetInitialAssessmentCategoriesAsync(
        CancellationToken cancellationToken = default)
        {
        var categories = await _context.Categories
            .Where(c =>
                !c.IsDeleted &&
                c.IsInInitialAssessment)
            .OrderBy(c => c.InitialAssessmentOrder)
            .Select(c =>
                new InitialAssessmentCategoryResponse
                    {
                    Id = c.Id,

                    Name = c.Name,

                    Order =
                        c.InitialAssessmentOrder
                    })
            .ToListAsync(cancellationToken);

        return new InitialAssessmentCategoriesResponse
            {
            Categories = categories
            };
        }
    public async Task<bool> AddCategoryToInitialAssessmentAsync(
       Guid categoryId,
       CancellationToken cancellationToken = default)
        {
        var category = await _context.Categories
            .FirstOrDefaultAsync(
                c =>
                    c.Id == categoryId &&
                    !c.IsDeleted,
                cancellationToken);

        if (category == null)
            return false;

        if (category.IsInInitialAssessment)
            return false;

        var lastOrder = await _context.Categories
            .Where(c =>
                c.IsInInitialAssessment &&
                !c.IsDeleted)
            .Select(c => (int?)c.InitialAssessmentOrder)
            .MaxAsync(cancellationToken) ?? 0;

        category.IsInInitialAssessment = true;
        category.InitialAssessmentOrder = lastOrder + 1;

        // البحث عن Config قديم Soft Delete
        var config = await _context.InitialAssessmentConfigs
            .Include(c => c.SelectedQuestions)
            .FirstOrDefaultAsync(
                c => c.CategoryId == categoryId,
                cancellationToken);

        if (config != null)
            {
            // إرجاع Config
            config.IsDeleted = false;

            // إرجاع الأسئلة التي كانت مختارة سابقًا
            foreach (var question in config.SelectedQuestions)
                {
                question.IsDeleted = false;
                }
            }
        else
            {
            // أول مرة نضيف التصنيف
            config = new InitialAssessmentConfig
                {
                Id = Guid.NewGuid(),

                CategoryId = categoryId,

                IsDeleted = false,

                SelectedQuestions = []
                };

            _context.InitialAssessmentConfigs.Add(config);
            }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<bool> RemoveCategoryFromInitialAssessmentAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
        {
        var category = await _context.Categories
            .FirstOrDefaultAsync(
                c =>
                    c.Id == categoryId &&
                    !c.IsDeleted,
                cancellationToken);

        if (category == null)
            return false;
        //يعني لو الـ Category موجودة بقاعدة البيانات، لكن الأدمن مش مضافها للتقييم الأولي، ما في داعي نحذفها.
        if (!category.IsInInitialAssessment)
            return false;

        category.IsInInitialAssessment = false;

        var configs = await _context.InitialAssessmentConfigs
            .Include(c => c.SelectedQuestions)
            .Where(c =>
                c.CategoryId == categoryId &&
                !c.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var config in configs)
            {
            config.IsDeleted = true;

            foreach (var question in config.SelectedQuestions)
                {
                question.IsDeleted = true;
                }
            }

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
        }
    public async Task<bool> AddQuestionsToInitialAssessmentAsync(
        AddInitialAssessmentQuestionsRequest request,
        CancellationToken cancellationToken = default)
        {
        if (request.QuestionIds == null || request.QuestionIds.Count == 0)
            return false;

        var questionIds = request.QuestionIds
            .Distinct()
            .ToList();

        // 1. جيب الأسئلة وتأكد أنها موجودة
        var questions = await _context.ActivityQuestions
            .Include(q => q.Activity)
            .Where(q =>
                questionIds.Contains(q.Id) &&
                !q.Activity.IsDeleted)
            .ToListAsync(cancellationToken);

        if (questions.Count != questionIds.Count)
            return false;

        // 2. جيب التصنيفات الخاصة بالأسئلة
        var categoryIds = questions
            .Select(q => q.Activity.CategoryId)
            .Distinct()
            .ToList();

        // 3. تأكد أن كل Category مضافة للتقييم الأولي
        var categories = await _context.Categories
            .Where(c =>
                categoryIds.Contains(c.Id) &&
                c.IsInInitialAssessment &&
                !c.IsDeleted)
            .ToListAsync(cancellationToken);

        if (categories.Count != categoryIds.Count)
            return false;

        // 4. تعامل مع كل Category
        foreach (var category in categories)
            {
            // جيب الـ Config الموجود سواء كان Active أو Soft Deleted
            var config = await _context.InitialAssessmentConfigs
                .FirstOrDefaultAsync(
                    c => c.CategoryId == category.Id,
                    cancellationToken);

            // إذا ما في Config أنشئ واحد
            if (config == null)
                {
                config = new InitialAssessmentConfig
                    {
                    Id = Guid.NewGuid(),
                    CategoryId = category.Id,
                    IsDeleted = false
                    };

                _context.InitialAssessmentConfigs.Add(config);

                await _context.SaveChangesAsync(cancellationToken);
                }
            else
                {
                // رجع الـ Config إذا كان Soft Deleted
                if (config.IsDeleted)
                    config.IsDeleted = false;
                }

            // 5. الأسئلة التابعة لهذا التصنيف
            var categoryQuestions = questions
                .Where(q => q.Activity.CategoryId == category.Id)
                .ToList();

            // 6. جيب الأسئلة المختارة مسبقًا مباشرة من DB
            var selectedQuestions = await _context.InitialAssessmentSelectedQuestions
                .Where(q =>
                    q.InitialAssessmentConfigId == config.Id)
                .ToListAsync(cancellationToken);

            // 7. احسب آخر Order
            var order = selectedQuestions
                .Where(q => !q.IsDeleted)
                .Select(q => q.Order)
                .DefaultIfEmpty(0)
                .Max() + 1;

            // 8. أضف الأسئلة
            foreach (var question in categoryQuestions)
                {
                var existingQuestion = selectedQuestions
                    .FirstOrDefault(q => q.QuestionId == question.Id);

                if (existingQuestion != null)
                    {
                    // إذا كان موجود لكنه Soft Deleted
                    if (existingQuestion.IsDeleted)
                        {
                        existingQuestion.IsDeleted = false;
                        }

                    continue;
                    }

                _context.InitialAssessmentSelectedQuestions.Add(
                    new InitialAssessmentSelectedQuestion
                        {
                        Id = Guid.NewGuid(),
                        InitialAssessmentConfigId = config.Id,
                        QuestionId = question.Id,
                        Order = order++,
                        IsDeleted = false
                        });
                }
            }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<bool> RemoveQuestionFromInitialAssessmentAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
        {
        var selectedQuestion =
            await _context.InitialAssessmentSelectedQuestions
                .FirstOrDefaultAsync(
                    q =>
                        q.QuestionId == questionId &&
                        !q.IsDeleted &&
                        !q.InitialAssessmentConfig.IsDeleted,
                    cancellationToken);

        if (selectedQuestion == null)
            return false;

        // Soft Delete
        selectedQuestion.IsDeleted = true;

        await _context.SaveChangesAsync(
            cancellationToken);

        return true;
        }


    public async Task<InitialAssessmentStartResponse?>
        StartInitialAssessmentAsync(
            Guid childId,
            CancellationToken cancellationToken = default)
        {
        // 1. نتأكد أن الطفل موجود
        var childExists = await _context.Children
            .AnyAsync(
                c => c.Id == childId,
                cancellationToken);

        if (!childExists)
            return null;


        // 2. نتأكد أن الطفل لم يأخذ التقييم الأولي من قبل
        var existingAssessment =
            await _context.InitialAssessments
                .AnyAsync(
                    a => a.ChildId == childId,
                    cancellationToken);

        if (existingAssessment)
            return null;


        // 3. نجيب إعدادات التقييم
        //    وهي التصنيفات والأسئلة التي اختارها الأدمن
        var configs = await _context.InitialAssessmentConfigs
            .Include(c => c.Category)

            .Include(c => c.SelectedQuestions
                .Where(q => !q.IsDeleted))

                .ThenInclude(q => q.Question)
                    .ThenInclude(q => q.Options)

            .Where(c =>
                !c.IsDeleted &&
                !c.Category.IsDeleted &&
                c.Category.IsInInitialAssessment)

            .ToListAsync(cancellationToken);


        // 4. إذا ما في أي إعداد للتقييم
        if (configs.Count == 0)
            return null;


        // 5. نبني التصنيفات والأسئلة
        var categories = configs
            .Select(config =>
                new InitialAssessmentCategoryDetailsResponse
                    {
                    Id = config.Category.Id,

                    Name = config.Category.Name,

                    Order =
                        config.Category.InitialAssessmentOrder,

                    Questions = config.SelectedQuestions
                        .Where(q => !q.IsDeleted)

                        .OrderBy(q => q.Order)

                        .Select(selectedQuestion =>
                            new InitialAssessmentQuestionResponse
                                {
                                Id =
                                    selectedQuestion.Question.Id,

                                QuestionText =
                                    selectedQuestion.Question
                                        .QuestionText,

                                QuestionImageUrl =
                                    selectedQuestion.Question
                                        .QuestionImageUrl,

                                Type =
                                    selectedQuestion.Question.Type,

                                Order =
                                    selectedQuestion.Order,

                                Options =
                                    selectedQuestion.Question.Options
                                        .OrderBy(o => o.Order)

                                        .Select(o =>
                                            new InitialAssessmentQuestionOptionResponse
                                                {
                                                Id = o.Id,

                                                OptionText =
                                                    o.OptionText,

                                                OptionImageUrl =
                                                    o.OptionImageUrl
                                                })
                                        .ToList()
                                })
                        .ToList()
                    })
            .OrderBy(c => c.Order)
            .ToList();


        // 6. إذا التصنيفات موجودة لكن ما فيها أسئلة
        if (categories.All(c => c.Questions.Count == 0))
            return null;


        // 7. ننشئ محاولة التقييم الخاصة بالطفل
        var assessment = new InitialAssessment
            {
            Id = Guid.NewGuid(),

            ChildId = childId,

            OverallScore = 0
            };


        // 8. نثبت أسئلة هذه المحاولة
        foreach (var config in configs)
            {
            foreach (var selectedQuestion in config.SelectedQuestions)
                {
                if (selectedQuestion.IsDeleted)
                    continue;

                assessment.QuestionResults.Add(
                    new InitialAssessmentQuestionResult
                        {
                        Id = Guid.NewGuid(),

                        InitialAssessmentId =
                            assessment.Id,

                        QuestionId =
                            selectedQuestion.QuestionId,

                        SelectedOptionId = null,

                        IsCorrect = null,

                        });
                }
            }


        // 9. نضيف التقييم
        _context.InitialAssessments.Add(assessment);


        // 10. نحفظ
        await _context.SaveChangesAsync(
            cancellationToken);


        // 11. نرجع AssessmentId + الأسئلة
        return new InitialAssessmentStartResponse
            {
            AssessmentId = assessment.Id,

            Categories = categories
            };
        }
    public async Task<SubmitAnswerResponse?>
        SubmitInitialAssessmentAnswerAsync(
            Guid assessmentId,
            SubmitInitialAssessmentAnswerRequest request,
            CancellationToken cancellationToken = default)
        {
        // 1. التأكد أن التقييم موجود
        var assessment = await _context.InitialAssessments
            .FirstOrDefaultAsync(
                a => a.Id == assessmentId,
                cancellationToken);

        if (assessment == null)
            {
            throw new KeyNotFoundException(
                $"التقييم غير موجود. AssessmentId: {assessmentId}");
            }


        // 2. التأكد أن السؤال موجود في قاعدة البيانات
        var question = await _context.ActivityQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(
                q => q.Id == request.QuestionId,
                cancellationToken);

        if (question == null)
            {
            throw new KeyNotFoundException(
                $"السؤال غير موجود. QuestionId: {request.QuestionId}");
            }


        // 3. التأكد أن السؤال موجود ضمن هذا التقييم
        var questionResult =
            await _context.InitialAssessmentQuestionResults
                .FirstOrDefaultAsync(
                    r =>
                        r.InitialAssessmentId == assessmentId &&
                        r.QuestionId == request.QuestionId,
                    cancellationToken);

        if (questionResult == null)
            {
            throw new InvalidOperationException(
                $"السؤال غير موجود ضمن هذا التقييم. " +
                $"AssessmentId: {assessmentId}, " +
                $"QuestionId: {request.QuestionId}");
            }


        // 4. التأكد أن الخيار موجود
        var selectedOption = question.Options
            .FirstOrDefault(
                o => o.Id == request.SelectedOptionId);

        if (selectedOption == null)
            {
            throw new KeyNotFoundException(
                $"الخيار المحدد غير موجود أو لا يتبع هذا السؤال. " +
                $"QuestionId: {request.QuestionId}, " +
                $"SelectedOptionId: {request.SelectedOptionId}");
            }


        // 5. التأكد أن الخيار تابع للسؤال
        if (selectedOption.QuestionId != request.QuestionId)
            {
            throw new InvalidOperationException(
                $"الخيار المحدد لا ينتمي إلى السؤال. " +
                $"QuestionId: {request.QuestionId}, " +
                $"SelectedOptionId: {request.SelectedOptionId}");
            }


        // 6. التأكد أن السؤال لم تتم الإجابة عليه مسبقًا
        if (questionResult.IsCorrect != null)
            {
            throw new InvalidOperationException(
                $"تمت الإجابة على هذا السؤال مسبقًا. " +
                $"QuestionId: {request.QuestionId}");
            }


        // 7. تحديد صحة الإجابة
        var isCorrect = selectedOption.IsCorrect;


        // 8. حفظ الإجابة
        questionResult.SelectedOptionId =
            request.SelectedOptionId;

        questionResult.IsCorrect =
            isCorrect;


        await _context.SaveChangesAsync(
            cancellationToken);


        // 9. إرجاع النتيجة
        return new SubmitAnswerResponse
            {
            QuestionId = request.QuestionId,
            IsCorrect = isCorrect
            };
        }


    public async Task<InitialAssessmentResultResponse?>
    CompleteInitialAssessmentAsync(
        Guid assessmentId,
        CancellationToken cancellationToken = default)
        {
        var assessment = await _context.InitialAssessments
        .Include(a => a.Child)
            .ThenInclude(c => c.Parent)
        .FirstOrDefaultAsync(
            a => a.Id == assessmentId,
            cancellationToken);

        if (assessment == null)
            return null;


        // 2. نجيب إجابات الأسئلة
        var results = await _context.InitialAssessmentQuestionResults
            .Include(r => r.Question)
                .ThenInclude(q => q.Activity)
                    .ThenInclude(a => a.Category)
            .Where(r =>
                r.InitialAssessmentId == assessmentId)
            .ToListAsync(cancellationToken);


        // 3. نتأكد أن كل الأسئلة انجاوبت
        if (results.Count == 0 ||
            results.Any(r => r.IsCorrect == null))
            {
            return null;
            }


        // 4. نحسب عدد الأسئلة الصحيحة
        var correctAnswers = results
            .Count(r => r.IsCorrect == true);


        // 5. العدد الكلي للأسئلة
        var totalQuestions = results.Count;


        // 6. النتيجة الكلية كنسبة مئوية
        var overallScore =
            (double)correctAnswers /
            totalQuestions * 100;


        // 7. نحسب نتيجة كل Category
        var categories = results
            .GroupBy(r => new
                {
                r.Question.Activity.CategoryId,
                CategoryName =
                    r.Question.Activity.Category.Name
                })
            .Select(group =>
            {
                var categoryTotal =
                    group.Count();

                var categoryCorrect =
                    group.Count(r =>
                        r.IsCorrect == true);

                var percentage =
                    (double)categoryCorrect /
                    categoryTotal * 100;

                return new CategoryResultDto
                    {
                    CategoryName =
                        group.Key.CategoryName,

                    Percentage =
                        (int)Math.Round(percentage)
                    };
            })
            .ToList();


        // 8. نحفظ النتيجة النهائية
        assessment.OverallScore =
            overallScore;


        await _context.SaveChangesAsync(
            cancellationToken);

        return new InitialAssessmentResultResponse
            {
            ChildId = assessment.ChildId,

            ChildName = assessment.Child.FullName,

            ParentId = assessment.Child.ParentId,

            ParentName = assessment.Child.Parent.FullName,

            OverallScore = overallScore,

            Categories = categories
            };
        }

    }