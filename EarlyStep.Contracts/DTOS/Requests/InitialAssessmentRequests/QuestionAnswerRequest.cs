

namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

public class QuestionAnswerRequest
    {
    public Guid QuestionId { get; set; }

    public Guid SelectedOptionId { get; set; }
    }