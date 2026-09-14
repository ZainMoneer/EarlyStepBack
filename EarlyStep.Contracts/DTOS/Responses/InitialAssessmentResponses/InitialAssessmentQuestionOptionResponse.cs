namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentQuestionOptionResponse
    {
    public Guid Id { get; set; }

    public string? OptionText { get; set; }

    public string? OptionImageUrl { get; set; }
    }