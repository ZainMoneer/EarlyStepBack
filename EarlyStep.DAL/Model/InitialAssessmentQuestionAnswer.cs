
namespace EarlyStep.DAL.Model;

public class InitialAssessmentQuestionAnswer
    {
    public Guid Id { get; set; }

    public Guid InitialAssessmentActivityId { get; set; }
    public InitialAssessmentActivity InitialAssessmentActivity { get; set; }

    public Guid QuestionId { get; set; }
    public ActivityQuestion Question { get; set; }

    public bool IsCorrect { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
    }