
namespace EarlyStep.DAL.Model;

public class ActivityQuestion
    {
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }
    public Activity Activity { get; set; }

    public string QuestionText { get; set; }

    public ICollection<ActivityOption> Options { get; set; } = [];
    }