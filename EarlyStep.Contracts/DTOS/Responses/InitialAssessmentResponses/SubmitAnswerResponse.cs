
namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class SubmitAnswerResponse
    {
    public Guid QuestionId { get; set; }

    public bool IsCorrect { get; set; }
    }