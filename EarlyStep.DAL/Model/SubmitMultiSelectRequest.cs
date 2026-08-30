
namespace EarlyStep.DAL.Model;

public class SubmitMultiSelectRequest
    {
    public Guid AssessmentId { get; set; }
    public Guid ActivityId { get; set; }
    public Guid QuestionId { get; set; }
    public List<Guid> SelectedOptionIds { get; set; } = [];   // قائمة خيارات، مش خيار وحيد
    }