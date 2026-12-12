using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;
using EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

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


    // ==========================================
    // Games: ألعاب جاهزة (مكتوبة في كود الواجهة)
    // ==========================================

    private const int MaxGameSlugLength = 100;

    private static readonly System.Text.RegularExpressions.Regex GameSlugPattern =
        new("^[a-z0-9]+(-[a-z0-9]+)*$");

    private static bool IsValidGameSlug(string? slug) =>
        !string.IsNullOrWhiteSpace(slug) &&
        slug.Length <= MaxGameSlugLength &&
        GameSlugPattern.IsMatch(slug);

    public async Task<InitialAssessmentGamesResponse>
        GetInitialAssessmentGamesAsync(
            CancellationToken cancellationToken = default)
        {
        var games = await _context.InitialAssessmentSelectedGames
            .AsNoTracking()
            .Where(g =>
                !g.InitialAssessmentConfig.IsDeleted &&
                !g.InitialAssessmentConfig.Category.IsDeleted &&
                g.InitialAssessmentConfig.Category.IsInInitialAssessment)
            .OrderBy(g => g.InitialAssessmentConfig.Category.InitialAssessmentOrder)
            .ThenBy(g => g.Order)
            .Select(g => new InitialAssessmentGameResponse
                {
                CategoryId = g.InitialAssessmentConfig.CategoryId,
                GameSlug = g.GameSlug,
                Order = g.Order
                })
            .ToListAsync(cancellationToken);

        return new InitialAssessmentGamesResponse
            {
            Games = games
            };
        }

    public async Task<bool> AddGamesToInitialAssessmentAsync(
        AddInitialAssessmentGamesRequest request,
        CancellationToken cancellationToken = default)
        {
        if (request is null ||
            request.CategoryId == Guid.Empty ||
            request.GameSlugs is null ||
            request.GameSlugs.Count == 0)
            return false;

        var slugs = request.GameSlugs
            .Select(slug => slug?.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        if (slugs.Any(slug => !IsValidGameSlug(slug)))
            return false;

        // التصنيف لازم يكون مضاف للتقييم الأولي
        var config = await _context.InitialAssessmentConfigs
            .Include(c => c.SelectedGames)
            .FirstOrDefaultAsync(
                c =>
                    c.CategoryId == request.CategoryId &&
                    !c.IsDeleted &&
                    !c.Category.IsDeleted &&
                    c.Category.IsInInitialAssessment,
                cancellationToken);

        if (config is null)
            return false;

        var order = config.SelectedGames
            .Select(g => g.Order)
            .DefaultIfEmpty(0)
            .Max() + 1;

        foreach (var slug in slugs)
            {
            if (config.SelectedGames.Any(g => g.GameSlug == slug))
                continue;

            _context.InitialAssessmentSelectedGames.Add(
                new InitialAssessmentSelectedGame
                    {
                    Id = Guid.NewGuid(),
                    InitialAssessmentConfigId = config.Id,
                    GameSlug = slug!,
                    Order = order++
                    });
            }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<bool> RemoveGameFromInitialAssessmentAsync(
        Guid categoryId,
        string gameSlug,
        CancellationToken cancellationToken = default)
        {
        var slug = gameSlug?.Trim().ToLowerInvariant();

        if (!IsValidGameSlug(slug))
            return false;

        var game = await _context.InitialAssessmentSelectedGames
            .FirstOrDefaultAsync(
                g =>
                    g.GameSlug == slug &&
                    g.InitialAssessmentConfig.CategoryId == categoryId &&
                    !g.InitialAssessmentConfig.IsDeleted,
                cancellationToken);

        if (game is null)
            return false;

        _context.InitialAssessmentSelectedGames.Remove(game);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }

    public async Task<SubmitGameResultResponse>
        SubmitInitialAssessmentGameResultAsync(
            Guid assessmentId,
            string gameSlug,
            SubmitInitialAssessmentGameResultRequest request,
            CancellationToken cancellationToken = default)
        {
        var slug = gameSlug?.Trim().ToLowerInvariant();

        if (request is null || !IsValidGameSlug(slug))
            throw new ArgumentException("Valid game slug is required.");

        if (double.IsNaN(request.Score) ||
            request.Score < 0 ||
            request.Score > 100)
            throw new ArgumentException("Score must be between 0 and 100.");

        if (request.CorrectCount < 0 ||
            request.TotalCount < 0 ||
            request.DurationSeconds < 0 ||
            (request.CorrectCount.HasValue &&
             request.TotalCount.HasValue &&
             request.CorrectCount > request.TotalCount))
            throw new ArgumentException("Invalid game counts.");

        var answers = request.Answers ?? new List<AssessmentGameAnswerDto>();
        if (answers.Count > 200 ||
            answers.Any(a =>
                a is null ||
                string.IsNullOrWhiteSpace(a.Prompt) ||
                a.Prompt.Length > 500 ||
                a.ChildAnswer?.Length > 500 ||
                a.CorrectAnswer?.Length > 500))
            throw new ArgumentException("Invalid answers.");

        var assessmentExists = await _context.InitialAssessments
            .AnyAsync(a => a.Id == assessmentId, cancellationToken);

        if (!assessmentExists)
            throw new KeyNotFoundException(
                $"Assessment not found: {assessmentId}");

        // اللعبة لازم تكون من ألعاب هذه المحاولة
        var gameResult = await _context.InitialAssessmentGameResults
            .FirstOrDefaultAsync(
                r =>
                    r.InitialAssessmentId == assessmentId &&
                    r.CategoryId == request.CategoryId &&
                    r.GameSlug == slug,
                cancellationToken);

        if (gameResult is null)
            throw new ArgumentException(
                "Game does not belong to this assessment.");

        if (gameResult.Score.HasValue)
            throw new InvalidOperationException(
                "This game has already been played.");

        gameResult.Score = Math.Round(request.Score, 2);
        gameResult.CorrectCount = request.CorrectCount;
        gameResult.TotalCount = request.TotalCount;
        gameResult.DurationSeconds = request.DurationSeconds;
        gameResult.AnswersJson = answers.Count == 0
            ? null
            : JsonSerializer.Serialize(answers.Select(a => new AssessmentGameAnswerDto
                {
                Prompt = a.Prompt.Trim(),
                ChildAnswer = a.ChildAnswer?.Trim(),
                CorrectAnswer = a.CorrectAnswer?.Trim(),
                IsCorrect = a.IsCorrect
                }));
        gameResult.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new SubmitGameResultResponse
            {
            CategoryId = gameResult.CategoryId,
            GameSlug = gameResult.GameSlug,
            Score = gameResult.Score.Value
            };
        }

    public Task<bool> HasInitialAssessmentAsync(
        Guid childId,
        CancellationToken cancellationToken = default) =>
        _context.InitialAssessments
            .AnyAsync(a => a.ChildId == childId, cancellationToken);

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

            .Include(c => c.SelectedGames)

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
                        .ToList(),

                    Games = config.SelectedGames
                        .OrderBy(g => g.Order)
                        .Select(g => new InitialAssessmentGameResponse
                            {
                            CategoryId = config.CategoryId,
                            GameSlug = g.GameSlug,
                            Order = g.Order
                            })
                        .ToList()
                    })
            .OrderBy(c => c.Order)
            .ToList();


        // 6. إذا التصنيفات موجودة لكن ما فيها أسئلة ولا ألعاب
        if (categories.All(c =>
                c.Questions.Count == 0 &&
                c.Games.Count == 0))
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

                        SelectedOptionIdsJson = null,

                        IsCorrect = null,

                        });
                }
            }


        // 8.5 نثبت ألعاب هذه المحاولة (النتيجة فاضية لحد ما الطفل يلعب)
        foreach (var config in configs)
            {
            foreach (var game in config.SelectedGames)
                {
                assessment.GameResults.Add(
                    new InitialAssessmentGameResult
                        {
                        Id = Guid.NewGuid(),
                        InitialAssessmentId = assessment.Id,
                        CategoryId = config.CategoryId,
                        GameSlug = game.GameSlug,
                        Order = game.Order,
                        Score = null
                        });
                }
            }


        // 9. نضيف التقييم
        _context.InitialAssessments.Add(assessment);


        try
            {
            await _context.SaveChangesAsync(cancellationToken);
            }
        catch (Exception ex)
            {
            Console.WriteLine("========== START ASSESSMENT ERROR ==========");
            Console.WriteLine(ex.ToString());
            Console.WriteLine("============================================");

            throw;
            }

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
        // ==========================================
        // 1. Validate assessment
        // ==========================================

        var assessment = await _context.InitialAssessments
            .FirstOrDefaultAsync(
                a => a.Id == assessmentId,
                cancellationToken);

        if (assessment is null)
            {
            throw new KeyNotFoundException(
                $"Assessment not found: {assessmentId}");
            }

        if (request is null || request.QuestionId == Guid.Empty)
            {
            throw new ArgumentException(
                "Valid QuestionId is required.");
            }

        // ==========================================
        // 2. Get question with options
        // ==========================================

        var question = await _context.ActivityQuestions
            .AsNoTracking()
            .Include(q => q.Options)
            .FirstOrDefaultAsync(
                q => q.Id == request.QuestionId &&
                     !q.IsDeleted,
                cancellationToken);

        if (question is null)
            {
            throw new KeyNotFoundException(
                $"Question not found: {request.QuestionId}");
            }

        // ==========================================
        // 3. Check question belongs to assessment
        // ==========================================

        var questionResult = await _context
            .InitialAssessmentQuestionResults
            .FirstOrDefaultAsync(
                r =>
                    r.InitialAssessmentId == assessmentId &&
                    r.QuestionId == request.QuestionId,
                cancellationToken);

        if (questionResult is null)
            {
            throw new ArgumentException(
                "Question does not belong to this assessment.");
            }

        // ==========================================
        // 4. Prevent answering twice
        // ==========================================

        if (questionResult.IsCorrect.HasValue)
            {
            throw new InvalidOperationException(
                "This question has already been answered.");
            }

        // ==========================================
        // 5. Get active options
        // ==========================================

        var options = question.Options
            .Where(o => !o.IsDeleted)
            .ToList();

        if (options.Count == 0)
            {
            throw new InvalidOperationException(
                "Question has no available options.");
            }

        bool isCorrect;
        List<Guid> selectedOptionIds;

        // ==========================================
        // 6. Grade based on QuestionType
        // ==========================================

        switch (question.Type)
            {
            // ======================================
            // SingleChoice
            // ======================================

            case QuestionType.SingleChoice:
                    {
                    if (!request.SelectedOptionId.HasValue ||
                        request.SelectedOptionIds is not null ||
                        request.OrderedOptionIds is not null)
                        {
                        throw new ArgumentException(
                            "Invalid SingleChoice answer format.");
                        }

                    var selectedOption = options.FirstOrDefault(
                        o => o.Id == request.SelectedOptionId.Value);

                    if (selectedOption is null)
                        {
                        throw new ArgumentException(
                            "Selected option does not belong to this question.");
                        }

                    isCorrect = selectedOption.IsCorrect;

                    selectedOptionIds =
                    [
                        selectedOption.Id
                    ];

                    break;
                    }

            // ======================================
            // MultiSelect
            // ======================================

            case QuestionType.MultiSelect:
                    {
                    if (request.SelectedOptionId.HasValue ||
                        request.OrderedOptionIds is not null ||
                        request.SelectedOptionIds is null ||
                        request.SelectedOptionIds.Count == 0)
                        {
                        throw new ArgumentException(
                            "Invalid MultiSelect answer format.");
                        }

                    selectedOptionIds = request.SelectedOptionIds;

                    // Prevent duplicate selections
                    if (selectedOptionIds.Distinct().Count()
                        != selectedOptionIds.Count)
                        {
                        throw new ArgumentException(
                            "Duplicate selected options.");
                        }

                    var validIds = options
                        .Select(o => o.Id)
                        .ToHashSet();

                    if (selectedOptionIds.Any(id =>
                        !validIds.Contains(id)))
                        {
                        throw new ArgumentException(
                            "One or more selected options are invalid.");
                        }

                    var correctIds = options
                        .Where(o => o.IsCorrect)
                        .Select(o => o.Id)
                        .ToHashSet();

                    if (correctIds.Count == 0)
                        {
                        throw new InvalidOperationException(
                            "MultiSelect question has no correct options.");
                        }

                    // ALL-OR-NOTHING grading
                    // All correct options must be selected,
                    // without missing or extra options.
                    isCorrect = selectedOptionIds
                        .ToHashSet()
                        .SetEquals(correctIds);

                    break;
                    }

            // ======================================
            // Sequence
            // ======================================

            case QuestionType.Sequence:
                    {
                    if (request.SelectedOptionId.HasValue ||
                        request.SelectedOptionIds is not null ||
                        request.OrderedOptionIds is null)
                        {
                        throw new ArgumentException(
                            "Invalid Sequence answer format.");
                        }

                    selectedOptionIds = request.OrderedOptionIds;

                    // Each option must be submitted exactly once
                    if (selectedOptionIds.Count != options.Count ||
                        selectedOptionIds.Distinct().Count()
                            != options.Count)
                        {
                        throw new ArgumentException(
                            "All sequence options must be submitted exactly once.");
                        }

                    var validIds = options
                        .Select(o => o.Id)
                        .ToHashSet();

                    if (selectedOptionIds.Any(id =>
                        !validIds.Contains(id)))
                        {
                        throw new ArgumentException(
                            "Invalid option in sequence.");
                        }

                    // Validate saved CorrectOrder
                    if (options.Any(o => !o.CorrectOrder.HasValue) ||
                        options.Select(o => o.CorrectOrder)
                            .Distinct().Count() != options.Count)
                        {
                        throw new InvalidOperationException(
                            "Invalid CorrectOrder configuration.");
                        }

                    var correctOrder = options
                        .OrderBy(o => o.CorrectOrder)
                        .Select(o => o.Id)
                        .ToList();

                    // Exact order required
                    isCorrect = selectedOptionIds
                        .SequenceEqual(correctOrder);

                    break;
                    }

            // ======================================
            // Unsupported question type
            // ======================================

            default:
                throw new NotSupportedException(
                    $"Unsupported question type: {question.Type}");
            }

        // ==========================================
        // 7. Save child's answer
        // ==========================================

        questionResult.SelectedOptionIdsJson =
            JsonSerializer.Serialize(selectedOptionIds);

        questionResult.IsCorrect = isCorrect;

        await _context.SaveChangesAsync(
            cancellationToken);

        // ==========================================
        // 8. Return answer result
        // ==========================================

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


        var gameResults = await _context.InitialAssessmentGameResults
            .Where(r =>
                r.InitialAssessmentId == assessmentId)
            .ToListAsync(cancellationToken);


        // 3. نتأكد أن كل الأسئلة انجاوبت وكل الألعاب انلعبت
        if (results.Count + gameResults.Count == 0 ||
            results.Any(r => r.IsCorrect == null) ||
            gameResults.Any(r => r.Score == null))
            {
            return null;
            }


        // 4-6. النتيجة الكلية = معدل كل العناصر:
        //      السؤال الصحيح 100 والخاطئ 0، واللعبة بنتيجتها (0-100)
        var overallScore = AverageScore(results, gameResults);


        // 7. نحسب نتيجة كل Category
        var categoryNames = await CategoryNamesAsync(
            results, gameResults, cancellationToken);

        var categories = CategoryIdsInOrder(results, gameResults)
            .Select(categoryId =>
            {
                var categoryQuestions = results
                    .Where(r => r.Question.Activity.CategoryId == categoryId)
                    .ToList();

                var categoryGames = gameResults
                    .Where(r => r.CategoryId == categoryId)
                    .ToList();

                return new CategoryResultDto
                    {
                    CategoryId = categoryId,

                    CategoryName =
                        categoryNames.GetValueOrDefault(categoryId, ""),

                    Percentage = (int)Math.Round(
                        AverageScore(categoryQuestions, categoryGames),
                        MidpointRounding.AwayFromZero),

                    TotalQuestions = categoryQuestions.Count,

                    CorrectAnswers = categoryQuestions
                        .Count(r => r.IsCorrect == true),

                    Games = ToGameDtos(categoryGames)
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
            AssessmentId = assessment.Id,


            Categories = categories
            };
        }
    public async Task<InitialAssessmentResultResponse?>
        GetInitialAssessmentResultAsync(
            Guid childId,
            Guid currentUserId,
            string currentUserRole,
            CancellationToken cancellationToken = default)
        {
        var hasAccess = currentUserRole switch
            {
                "Admin" => await _context.Children
                    .AnyAsync(c =>
                        c.Id == childId,
                        cancellationToken),

                "أخصائي/ة" => await _context.Children
                    .AnyAsync(c =>
                        c.Id == childId &&
                        c.SpecialistId == currentUserId,
                        cancellationToken),

                _ => false
                };

        if (!hasAccess)
            {
            throw new UnauthorizedAccessException(
                "You are not authorized to view this assessment result.");
            }
        // 1. Get assessment
        var assessment = await _context.InitialAssessments
            .AsNoTracking()
            .Include(a => a.Child)
                .ThenInclude(c => c.Parent)
            .FirstOrDefaultAsync(
                a => a.ChildId == childId,
                cancellationToken);

        if (assessment is null)
            return null;

        // 2. Get question results and options
        var results = await _context.InitialAssessmentQuestionResults
            .AsNoTracking()
            .Include(r => r.Question)
                .ThenInclude(q => q.Options)
            .Include(r => r.Question)
                .ThenInclude(q => q.Activity)
                    .ThenInclude(a => a.Category)
            .Where(r =>
                r.InitialAssessmentId == assessment.Id)
            .ToListAsync(cancellationToken);

        var gameResults = await _context.InitialAssessmentGameResults
            .AsNoTracking()
            .Where(r =>
                r.InitialAssessmentId == assessment.Id)
            .ToListAsync(cancellationToken);

        // 3. Don't return incomplete assessments
        if (results.Count + gameResults.Count == 0 ||
            results.Any(r => r.IsCorrect == null) ||
            gameResults.Any(r => r.Score == null))
            {
            return null;
            }

        var categoryNames = await CategoryNamesAsync(
            results, gameResults, cancellationToken);

        // 4. Group by category (questions and games)
        var categories = CategoryIdsInOrder(results, gameResults)
            .Select(categoryId =>
            {
                var group = results
                    .Where(r => r.Question.Activity.CategoryId == categoryId)
                    .ToList();

                var categoryGames = gameResults
                    .Where(r => r.CategoryId == categoryId)
                    .ToList();

                var total = group.Count;
                var correct = group.Count(r => r.IsCorrect == true);

                var percentage = (int)Math.Round(
                    AverageScore(group, categoryGames),
                    MidpointRounding.AwayFromZero);

                var questionDetails = group
                    .OrderBy(r => r.Question.Order)
                    .Select(r =>
                    {
                        var question = r.Question;

                        // IDs saved when the child submitted the answer
                        var selectedIds = string.IsNullOrWhiteSpace(
                            r.SelectedOptionIdsJson)
                            ? new List<Guid>()
                            : System.Text.Json.JsonSerializer
                                .Deserialize<List<Guid>>(
                                    r.SelectedOptionIdsJson)
                                ?? new List<Guid>();

                        var optionLookup = question.Options
                            .ToDictionary(o => o.Id);

                        // Preserve child's submitted order
                        var childAnswers = selectedIds
                            .Where(id => optionLookup.ContainsKey(id))
                            .Select(id => optionLookup[id])
                            .Select(o => new AssessmentAnswerOptionDto
                                {
                                OptionId = o.Id,
                                OptionText = o.OptionText,
                                OptionImageUrl = o.OptionImageUrl
                                })
                            .ToList();

                        // Correct answer depends on question type
                        var correctOptions =
                            question.Type == QuestionType.Sequence
                            ? question.Options
                                .OrderBy(o => o.CorrectOrder)
                                .ToList()
                            : question.Options
                                .Where(o => o.IsCorrect)
                                .OrderBy(o => o.Order)
                                .ToList();

                        var correctAnswers = correctOptions
                            .Select(o => new AssessmentAnswerOptionDto
                                {
                                OptionId = o.Id,
                                OptionText = o.OptionText,
                                OptionImageUrl = o.OptionImageUrl
                                })
                            .ToList();

                        return new AssessmentQuestionDetailDto
                            {
                            QuestionId = question.Id,
                            QuestionText = question.QuestionText,
                            QuestionType = question.Type.ToString(),
                            IsCorrect = r.IsCorrect == true,
                            ChildAnswers = childAnswers,
                            CorrectAnswers = correctAnswers
                            };
                    })
                    .ToList();

                return new CategoryResultDto
                    {
                    CategoryId = categoryId,
                    CategoryName =
                        categoryNames.GetValueOrDefault(categoryId, ""),
                    Percentage = percentage,
                    TotalQuestions = total,
                    CorrectAnswers = correct,
                    Questions = questionDetails,
                    Games = ToGameDtos(categoryGames)
                    };
            })
            .OrderBy(c => c.Percentage)
            .ToList();

        // 5. Return detailed result
        return new InitialAssessmentResultResponse
            {
            AssessmentId = assessment.Id,

            ChildId = assessment.ChildId,
            ChildName = assessment.Child.FullName,

            ParentId = assessment.Child.ParentId,
            ParentName = assessment.Child.Parent.FullName,

            OverallScore = assessment.OverallScore,
            Categories = categories
            };
        }

    
    // ==========================================
    // Helpers: نتيجة تجمع الأسئلة والألعاب
    // ==========================================

    // السؤال الصحيح = 100، الخاطئ = 0، اللعبة = نتيجتها (0-100)
    private static double AverageScore(
        IReadOnlyCollection<InitialAssessmentQuestionResult> questions,
        IReadOnlyCollection<InitialAssessmentGameResult> games)
        {
        var count = questions.Count + games.Count;

        if (count == 0)
            return 0;

        var sum =
            questions.Count(r => r.IsCorrect == true) * 100.0 +
            games.Sum(r => r.Score ?? 0);

        return sum / count;
        }

    private static List<Guid> CategoryIdsInOrder(
        IEnumerable<InitialAssessmentQuestionResult> questions,
        IEnumerable<InitialAssessmentGameResult> games) =>
        questions
            .Select(r => r.Question.Activity.CategoryId)
            .Concat(games.OrderBy(g => g.Order).Select(g => g.CategoryId))
            .Distinct()
            .ToList();

    private async Task<Dictionary<Guid, string>> CategoryNamesAsync(
        IEnumerable<InitialAssessmentQuestionResult> questions,
        IEnumerable<InitialAssessmentGameResult> games,
        CancellationToken cancellationToken)
        {
        var ids = CategoryIdsInOrder(questions, games);

        return await _context.Categories
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);
        }

    private static List<AssessmentGameResultDto> ToGameDtos(
        IEnumerable<InitialAssessmentGameResult> games) =>
        games
            .OrderBy(g => g.Order)
            .Select(g => new AssessmentGameResultDto
                {
                GameSlug = g.GameSlug,
                Score = g.Score ?? 0,
                CorrectCount = g.CorrectCount,
                TotalCount = g.TotalCount,
                DurationSeconds = g.DurationSeconds,
                Answers = ReadAnswers(g.AnswersJson)
                })
            .ToList();

    private static List<AssessmentGameAnswerDto> ReadAnswers(string? json)
        {
        if (string.IsNullOrWhiteSpace(json))
            return new List<AssessmentGameAnswerDto>();
        try
            {
            return JsonSerializer.Deserialize<List<AssessmentGameAnswerDto>>(json)
                ?? new List<AssessmentGameAnswerDto>();
            }
        catch (JsonException)
            {
            return new List<AssessmentGameAnswerDto>();
            }
        }
}