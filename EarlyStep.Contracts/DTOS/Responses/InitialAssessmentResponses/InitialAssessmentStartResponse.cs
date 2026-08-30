namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

// لما الطفل يبلش تقييم جديد
public class InitialAssessmentStartResponse
    {
    public Guid AssessmentId { get; set; }
    public List<InitialAssessmentActivityDto> Activities { get; set; } = [];
    }
