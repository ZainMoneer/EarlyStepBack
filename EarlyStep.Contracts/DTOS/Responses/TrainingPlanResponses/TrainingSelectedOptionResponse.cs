

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class TrainingSelectedOptionResponse
    {
    public Guid Id { get; set; }

    public string? OptionText { get; set; }
    public string? OptionImageUrl { get; set; }
    }