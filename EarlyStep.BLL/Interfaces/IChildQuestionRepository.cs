using EarlyStep.Contracts.DTOS.Requests.ChildQuestionRequests;
using EarlyStep.Contracts.DTOS.Responses.ChildQuestionResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IChildQuestionRepository
    {
    Task<List<ChildQuestionResponse>> GetForChildAsync(
        Guid currentUserId, Guid childId, bool isSpecialist, CancellationToken cancellationToken = default);

    Task<ChildQuestionResponse> CreateAsync(
        Guid specialistId, Guid childId, CreateChildQuestionRequest request, CancellationToken cancellationToken = default);

    Task<ChildQuestionResponse> UpdateAsync(
        Guid specialistId, Guid questionId, UpdateChildQuestionRequest request, CancellationToken cancellationToken = default);

    Task<ChildQuestionResponse> AnswerAsync(
        Guid teacherId, Guid questionId, AnswerChildQuestionRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid specialistId, Guid questionId, CancellationToken cancellationToken = default);
    }
