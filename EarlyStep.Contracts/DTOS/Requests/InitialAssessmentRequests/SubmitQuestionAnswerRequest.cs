

namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

public class SubmitQuestionAnswerRequest
    {
    public Guid QuestionId { get; set; }

    public List<Guid> SelectedOptionIds { get; set; } = [];
    }