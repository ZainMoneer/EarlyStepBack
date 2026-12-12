// نتيجة لعبة واحدة داخل محاولة تقييم أولي لطفل.
// تنشأ عند بدء التقييم (Score = null) وتمتلئ لما الطفل ينهي اللعبة.

namespace EarlyStep.DAL.Model;

public class InitialAssessmentGameResult
    {
    public Guid Id { get; set; }

    public Guid InitialAssessmentId { get; set; }
    public InitialAssessment InitialAssessment { get; set; }

    public Guid CategoryId { get; set; }

    public string GameSlug { get; set; }

    public int Order { get; set; }

    // من 0 إلى 100
    public double? Score { get; set; }

    public int? CorrectCount { get; set; }

    public int? TotalCount { get; set; }

    public int? DurationSeconds { get; set; }

    public DateTime? CompletedAt { get; set; }

    // إجابات الطفل لكل سؤال أو جولة (JSON)؛ فارغة للنتائج القديمة
    public string? AnswersJson { get; set; }
    }
