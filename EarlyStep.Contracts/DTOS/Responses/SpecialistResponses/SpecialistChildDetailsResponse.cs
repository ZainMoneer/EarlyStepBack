using EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;
using EarlyStep.Contracts.DTOS.Responses.ReportResponses;

namespace EarlyStep.Contracts.DTOS.Responses.SpecialistResponses;

public class SpecialistChildDetailsResponse
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public Guid ParentId { get; set; }

    public string ParentName { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Gender { get; set; } = string.Empty;

    public InitialAssessmentResultResponse? InitialAssessment { get; set; }

    public ReportResponse? Report { get; set; }

    public int ProgressPercentage { get; set; }
}