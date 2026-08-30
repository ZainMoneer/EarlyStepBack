
namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

// النتيجة النهائية (زي شاشة "أحسنت يا اورتن")
public class InitialAssessmentResultResponse
    {
    public double OverallScore { get; set; }
    public List<CategoryResultDto> Categories { get; set; } = [];
    }
