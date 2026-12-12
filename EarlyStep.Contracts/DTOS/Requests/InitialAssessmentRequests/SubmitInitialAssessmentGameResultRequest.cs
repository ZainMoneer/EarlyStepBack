using EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

// نتيجة الطفل في لعبة من ألعاب التقييم الأولي
public class SubmitInitialAssessmentGameResultRequest
    {
    public Guid CategoryId { get; set; }

    // من 0 إلى 100
    public double Score { get; set; }

    public int? CorrectCount { get; set; }

    public int? TotalCount { get; set; }

    public int? DurationSeconds { get; set; }

    // اختياري: إجابة الطفل لكل سؤال أو جولة
    public List<AssessmentGameAnswerDto>? Answers { get; set; }
    }
