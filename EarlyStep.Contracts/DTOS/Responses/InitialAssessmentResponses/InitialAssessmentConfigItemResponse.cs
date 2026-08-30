
namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentConfigItemResponse
    {
    public Guid ActivityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public int? Order { get; set; }
    }