namespace EarlyStep.DAL.Model;

public class ActivityOption
    {
    public Guid Id { get; set; }

    public Guid QuestionId { get; set; }
    public ActivityQuestion Question { get; set; }

    public string OptionText { get; set; }

    public bool IsCorrect { get; set; }

    }