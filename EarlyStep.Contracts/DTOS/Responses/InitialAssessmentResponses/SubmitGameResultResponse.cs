namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class SubmitGameResultResponse
    {
    public Guid CategoryId { get; set; }

    public string GameSlug { get; set; }

    public double Score { get; set; }
    }
