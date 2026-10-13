
namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentResultResponse
    {
    public Guid ChildId { get; set; }

    public string ChildName { get; set; }

    public Guid ParentId { get; set; }

    public string ParentName { get; set; }

    public double OverallScore { get; set; }

    public List<CategoryResultDto> Categories { get; set; } = [];
    public Guid AssessmentId { get; set; }

    }