

namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

public class SubmitInitialAssessmentActivityRequest
    {
    public Guid AssessmentId { get; set; }
    public Guid ActivityId { get; set; }
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public int ResponseTimeSeconds { get; set; }
    }