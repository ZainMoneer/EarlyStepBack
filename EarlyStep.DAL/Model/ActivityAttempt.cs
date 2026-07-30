namespace EarlyStep.DAL.Model;
public class ActivityAttempt
    {
    public Guid Id { get; set; }

    public Guid TrainingPlanActivityId { get; set; }
    public TrainingPlanActivity TrainingPlanActivity { get; set; } 


    public int Score { get; set; }
    public double Accuracy { get; set; }

    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }

    public int ResponseTimeSeconds { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }