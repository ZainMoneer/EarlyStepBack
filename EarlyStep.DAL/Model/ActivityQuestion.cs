
namespace EarlyStep.DAL.Model;

public enum QuestionType
    {
    SingleChoice,
    MultiSelect,
    Sequence,
    Matching
    }
public class ActivityQuestion
    {
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }
    public Activity Activity { get; set; }

    public string QuestionText { get; set; } = string.Empty; // ممكن يكون نص عادي، أو حرف واحد متل "ب"
    public string? QuestionImageUrl { get; set; } // اختياري - لو السؤال نفسه صورة (بعض الألعاب)
    public QuestionType Type { get; set; }   // جديد
    public int Order { get; set; }            // جديد
    public ICollection<QuestionOption> Options { get; set; } = [];
    }