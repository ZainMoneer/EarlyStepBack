namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

public class SetInitialAssessmentConfigRequest
    {
    public List<InitialAssessmentConfigItemRequest> Activities { get; set; } = [];
    }
