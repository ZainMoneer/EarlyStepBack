namespace EarlyStep.DAL.Model;

public class SubmitSequenceRequest
    {
    public Guid AssessmentId { get; set; }
    public Guid ActivityId { get; set; }
    public Guid QuestionId { get; set; }
    public List<Guid> OrderedOptionIds { get; set; } = [];   // بترتيب اختيار الطفل بالضبط
    }