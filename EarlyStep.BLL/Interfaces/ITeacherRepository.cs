using EarlyStep.Contracts.DTOS.Requests.TeacherRequests;
using EarlyStep.Contracts.DTOS.Responses.TeacherResponses;

namespace EarlyStep.BLL.Interfaces;

public interface ITeacherRepository
    {
    Task<TeacherDashboardResponse>
        GetDashboardAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default);

    Task<List<TeacherChildResponse>>
        GetChildrenAsync(
            Guid teacherId,
            CancellationToken cancellationToken = default);
    Task<List<TrainingPlanFeedbackResponse>> GetChildFeedbacksAsync(
      Guid currentUserId,
      Guid childId,
      bool isSpecialist,
      CancellationToken cancellationToken = default);

    Task<TrainingPlanFeedbackResponse?> GetFeedbackByIdAsync(
        Guid currentUserId,
        Guid feedbackId,
        bool isSpecialist,
        CancellationToken cancellationToken = default);

    Task<TrainingPlanFeedbackResponse>
        CreateFeedbackAsync(
            Guid teacherId,
            Guid childId,
            CreateTrainingPlanFeedbackRequest request,
            CancellationToken cancellationToken = default);

    Task<bool>
        UpdateFeedbackAsync(
            Guid teacherId,
            Guid feedbackId,
            UpdateTrainingPlanFeedbackRequest request,
            CancellationToken cancellationToken = default);

    Task<bool>
        DeleteFeedbackAsync(
            Guid teacherId,
            Guid feedbackId,
            CancellationToken cancellationToken = default);
    }