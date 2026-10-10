namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

public class SubmitInitialAssessmentAnswerRequest
    {
    public Guid QuestionId { get; set; }

    // SingleChoice
    public Guid? SelectedOptionId { get; set; }

    // MultiSelect
    public List<Guid>? SelectedOptionIds { get; set; }

    // Sequence
    public List<Guid>? OrderedOptionIds { get; set; }
    }