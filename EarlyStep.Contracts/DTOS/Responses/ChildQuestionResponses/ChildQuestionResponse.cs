namespace EarlyStep.Contracts.DTOS.Responses.ChildQuestionResponses;

public class ChildQuestionResponse
    {
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }

    public Guid SpecialistId { get; set; }
    public string SpecialistName { get; set; }

    public string Text { get; set; }

    /// <summary>null = لم يجب المعلم بعد.</summary>
    public bool? Answer { get; set; }

    public string? TeacherNote { get; set; }

    public string? AnsweredByName { get; set; }

    public DateTime? AnsweredAt { get; set; }

    public DateTime CreatedAt { get; set; }
    }
