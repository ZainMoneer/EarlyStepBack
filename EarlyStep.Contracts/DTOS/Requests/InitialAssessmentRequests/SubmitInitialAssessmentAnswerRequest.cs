namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

public class SubmitInitialAssessmentAnswerRequest
    {
    public Guid QuestionId { get; set; }

    public Guid SelectedOptionId { get; set; }

    }