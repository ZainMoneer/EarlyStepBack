namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

// الألعاب التي اختارها الأدمن للتقييم الأولي
public class InitialAssessmentGamesResponse
    {
    public List<InitialAssessmentGameResponse> Games { get; set; } = [];
    }
