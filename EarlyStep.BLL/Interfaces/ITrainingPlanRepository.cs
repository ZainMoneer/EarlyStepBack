using EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;
using EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;
using EarlyStep.DAL.Model;

namespace EarlyStep.BLL.Interfaces;

public interface ITrainingPlanRepository
    {

    Task<TrainingPlanResponse?> GetChildTrainingPlanAsync(
        Guid specialistId,
        Guid childId,
        CancellationToken cancellationToken = default);

    Task<TrainingPlanActivityResponse?> AssignActivityToChildAsync(
        Guid specialistId,
        Guid childId,
        AssignActivityToChildRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveActivityFromTrainingPlanAsync(
        Guid specialistId,
        Guid childId,
        Guid activityId,
        CancellationToken cancellationToken = default);



    // جلب Activities المتاحة للأخصائي حتى تظهر في نافذة "تعيين نشاط"
    Task<List<AvailableActivityResponse>> GetAvailableActivitiesForChildAsync(
        Guid specialistId,
        Guid childId,
        ActivityType? type = null,
        CancellationToken cancellationToken = default);



    // عدد الألعاب والاختبارات
    Task<ActivityTabsResponse> GetChildActivitiesSummaryAsync(
        Guid childId,
        CancellationToken cancellationToken = default);

    Task<List<ChildActivityResponse>> GetChildActivitiesAsync(
        Guid childId,
        ActivityType type,
        CancellationToken cancellationToken = default);

    Task<ChildActivityDetailsResponse?> GetChildActivityByIdAsync(
        Guid childId,
        Guid activityId,
        CancellationToken cancellationToken = default);

    //Task<bool> SubmitAnswerAsync(
    //    Guid childId,
    //    Guid planActivityId,
    //    Guid planQuestionId,
    //    SubmitTrainingPlanAnswerRequest request,
    //    CancellationToken cancellationToken = default);

    //Task<bool> CompleteActivityAsync(
    //    Guid childId,
    //    Guid planActivityId,
    //    CancellationToken cancellationToken = default);
    }