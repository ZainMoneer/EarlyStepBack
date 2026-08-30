namespace EarlyStep.DAL.Model;

public class SubmitMatchingPairRequest
    {
    public Guid AssessmentId { get; set; }
    public Guid ActivityId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid FirstOptionId { get; set; }    // أول بطاقة قلبها
    public Guid SecondOptionId { get; set; }   // ثاني بطاقة قلبها
    }