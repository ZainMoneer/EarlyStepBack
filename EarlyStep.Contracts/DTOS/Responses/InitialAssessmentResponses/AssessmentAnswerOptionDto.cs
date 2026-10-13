

namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class AssessmentAnswerOptionDto
    {
    public Guid OptionId { get; set; }
    public string? OptionText { get; set; }
    public string? OptionImageUrl { get; set; }
    }