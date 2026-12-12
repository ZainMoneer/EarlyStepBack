using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;


public class TrainingActivityResultResponse
    {
    public Guid TrainingPlanActivityId { get; set; }

    public Guid ActivityId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }

    public ActivityType Type { get; set; }

    public int Order { get; set; }
    public DateTime AssignedAt { get; set; }

    public int? Score { get; set; }

    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }

    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }

    public List<TrainingQuestionResultResponse> Questions { get; set; } = new();

    // للألعاب: مدة اللعب وجولات اللعبة كما حُفظت
    public int? DurationSeconds { get; set; }

    public List<GameRoundAnswerDto> GameAnswers { get; set; } = new();
    }
