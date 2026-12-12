namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class AssessmentGameResultDto
    {
    public string GameSlug { get; set; }

    public double Score { get; set; }

    public int? CorrectCount { get; set; }

    public int? TotalCount { get; set; }

    public int? DurationSeconds { get; set; }

    // إجابات الطفل (فارغة للنتائج التي حُفظت قبل إضافتها)
    public List<AssessmentGameAnswerDto> Answers { get; set; } = new();
    }
