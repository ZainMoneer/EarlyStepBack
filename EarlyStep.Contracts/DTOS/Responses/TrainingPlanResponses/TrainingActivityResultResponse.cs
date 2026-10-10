using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class TrainingActivityResultResponse
    {
    public Guid TrainingPlanActivityId { get; set; }

    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }

    public double Accuracy { get; set; }
    public double ResponseTimeSeconds { get; set; }

    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }

    public List<TrainingQuestionResultResponse> Questions { get; set; } = [];
    }

