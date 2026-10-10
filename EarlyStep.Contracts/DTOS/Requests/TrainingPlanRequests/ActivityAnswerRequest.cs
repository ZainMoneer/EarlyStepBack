namespace EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;


public class ActivityAnswerRequest
    {
    public Guid QuestionId { get; set; }


    // SingleChoice
    public Guid? SelectedOptionId { get; set; }

    // MultiSelect
    public List<Guid>? SelectedOptionIds { get; set; }

    // Sequence
    public List<Guid>? OrderedOptionIds { get; set; }
    }