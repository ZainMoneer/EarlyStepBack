using EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentStartResponse
    {
    public Guid AssessmentId { get; set; }

    public List<InitialAssessmentCategoryDetailsResponse> Categories { get; set; } = [];
    }