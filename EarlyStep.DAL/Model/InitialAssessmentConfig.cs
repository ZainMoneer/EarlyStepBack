namespace EarlyStep.DAL.Model;

// هاد الجدول بيمثل "قرار الأدمن": شو الألعاب المعتمدة للتقييم الأولي
public class InitialAssessmentConfig
    {
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }
    public Activity Activity { get; set; }

    public int Order { get; set; } // ترتيب اللعبة (1, 2, 3, 4)
    }