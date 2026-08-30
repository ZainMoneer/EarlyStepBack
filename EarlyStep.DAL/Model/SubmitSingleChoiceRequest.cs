

namespace EarlyStep.DAL.Model;

public class SubmitSingleChoiceRequest
    {
    public Guid AssessmentId { get; set; }
    public Guid ActivityId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid SelectedOptionId { get; set; }   // خيار واحد بس
    }