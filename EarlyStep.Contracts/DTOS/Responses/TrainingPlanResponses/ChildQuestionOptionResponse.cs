namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class ChildQuestionOptionResponse
    {
    public Guid Id { get; set; }

    public string? OptionText { get; set; }

    public string? OptionImageUrl { get; set; }

    public int Order { get; set; }

    public int? CorrectOrder { get; set; }

    }