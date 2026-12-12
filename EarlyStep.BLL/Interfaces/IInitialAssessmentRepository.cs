using EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;
using EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IInitialAssessmentRepository
    {
    // Categories

    Task<bool> AddCategoryToInitialAssessmentAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveCategoryFromInitialAssessmentAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<InitialAssessmentCategoriesResponse>
        GetInitialAssessmentCategoriesAsync(
            CancellationToken cancellationToken = default);


    Task<bool> AddQuestionsToInitialAssessmentAsync(
        AddInitialAssessmentQuestionsRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveQuestionFromInitialAssessmentAsync(
        Guid questionId,
        CancellationToken cancellationToken = default);


    // Games (ألعاب جاهزة من كود الواجهة)

    Task<InitialAssessmentGamesResponse> GetInitialAssessmentGamesAsync(
        CancellationToken cancellationToken = default);

    Task<bool> AddGamesToInitialAssessmentAsync(
        AddInitialAssessmentGamesRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveGameFromInitialAssessmentAsync(
        Guid categoryId,
        string gameSlug,
        CancellationToken cancellationToken = default);

    Task<SubmitGameResultResponse> SubmitInitialAssessmentGameResultAsync(
        Guid assessmentId,
        string gameSlug,
        SubmitInitialAssessmentGameResultRequest request,
        CancellationToken cancellationToken = default);


    // هل للطفل محاولة تقييم أولي سابقة؟ (لتمييز «أكمل التقييم» عن «التقييم غير جاهز»)
    Task<bool> HasInitialAssessmentAsync(
        Guid childId,
        CancellationToken cancellationToken = default);

    Task<InitialAssessmentStartResponse?>
        StartInitialAssessmentAsync(
            Guid childId,
            CancellationToken cancellationToken = default);

    Task<SubmitAnswerResponse?> SubmitInitialAssessmentAnswerAsync(
        Guid assessmentId,
        SubmitInitialAssessmentAnswerRequest request,
        CancellationToken cancellationToken = default);

    Task<InitialAssessmentResultResponse?>
    CompleteInitialAssessmentAsync(
        Guid assessmentId,
        CancellationToken cancellationToken = default);

    Task<InitialAssessmentResultResponse?>
         GetInitialAssessmentResultAsync(
             Guid childId,
             Guid currentUserId,
             string currentUserRole,
             CancellationToken cancellationToken = default);

    }