namespace EarlyStep.Contracts.DTOS.Responses.TeacherResponses;

public class TrainingPlanFeedbackResponse
{
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public string ChildName { get; set; }

    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; }

    public string Content { get; set; }

    public DateTime CreatedAt { get; set; }
}