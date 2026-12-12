using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class TrainingPlanActivityResponse
    {
    public Guid trainingPlanActivityId { get; set; }

    public Guid ActivityId { get; set; }

    public string Title { get; set; }

    public string? Description { get; set; }

    public string? IconUrl { get; set; }

    // مفتاح اللعبة بالكود (عشان تفتح اللعبة الصح)
    public string? Slug { get; set; }

    public ActivityType Type { get; set; }

    public int Order { get; set; }

    public DateTime AssignedAt { get; set; }

    public int? Score { get; set; }

    public int? CorrectAnswers { get; set; }

    public int? WrongAnswers { get; set; }


    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }
    }