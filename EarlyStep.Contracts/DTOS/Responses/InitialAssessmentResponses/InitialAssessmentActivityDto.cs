namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentActivityDto
    {
    public Guid ActivityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int Order { get; set; }
    }
