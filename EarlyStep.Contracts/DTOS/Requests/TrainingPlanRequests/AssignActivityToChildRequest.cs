namespace EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;

public class AssignActivityToChildRequest
    {
    // نشاط موجود بجدول الأنشطة
    public Guid ActivityId { get; set; }

    // أو قالب لعبة جاهز من المنصة (بدون ActivityId): السيرفر بيستخدم نشاط اللعبة
    // بنفس الـ Slug إذا موجود، وإلا بيعمله
    public string? GameSlug { get; set; }

    public string? GameTitle { get; set; }

    public string? GameDescription { get; set; }

    // اسم التصنيف (بيترابط بتصنيف بنفس الاسم أو بينعمل)
    public string? CategoryName { get; set; }
    }