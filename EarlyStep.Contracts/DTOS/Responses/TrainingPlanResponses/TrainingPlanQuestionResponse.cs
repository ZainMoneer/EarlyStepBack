using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;
// for specialist 
public class TrainingPlanQuestionResponse
    {
    public Guid Id { get; set; }

    public Guid QuestionId { get; set; }

    public string? QuestionText { get; set; }

    public string? QuestionImageUrl { get; set; }

    public QuestionType Type { get; set; }

    public int Order { get; set; }

    public string? Answer { get; set; }

    public bool? IsCorrect { get; set; }

    public DateTime? AnsweredAt { get; set; }
    }