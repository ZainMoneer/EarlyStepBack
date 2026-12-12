namespace EarlyStep.DAL.Model;

/*
 * سؤال نعم/لا يكتبه الأخصائي لمعلم الطفل
 * (مثال: هل يميّز الطفل بين حرف ك وحرف ق؟) والمعلم يجيب بنعم أو لا.
 * Answer = null يعني أن المعلم لم يجب بعد.
 */
public class ChildTeacherQuestion
    {
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child Child { get; set; }

    public Guid SpecialistId { get; set; }
    public ApplicationUser Specialist { get; set; }

    public string Text { get; set; }

    public bool? Answer { get; set; }

    // ملاحظة إضافية اختيارية من المعلم مع الإجابة
    public string? TeacherNote { get; set; }

    public Guid? AnsweredById { get; set; }
    public ApplicationUser? AnsweredBy { get; set; }

    public DateTime? AnsweredAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
