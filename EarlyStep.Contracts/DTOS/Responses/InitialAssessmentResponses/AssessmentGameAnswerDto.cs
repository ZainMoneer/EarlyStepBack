namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

// إجابة الطفل على سؤال (اختبار) أو جولة (لعبة) داخل لعبة من ألعاب التقييم الأولي.
public class AssessmentGameAnswerDto
    {
    // نص السؤال أو الجولة
    public string Prompt { get; set; } = string.Empty;

    // ما اختاره أو فعله الطفل
    public string? ChildAnswer { get; set; }

    // الإجابة الصحيحة (إن وُجدت)
    public string? CorrectAnswer { get; set; }

    public bool? IsCorrect { get; set; }
    }
