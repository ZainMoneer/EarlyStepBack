namespace EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;

// الأدمن يضيف ألعابًا جاهزة إلى تصنيف داخل التقييم الأولي
public class AddInitialAssessmentGamesRequest
    {
    public Guid CategoryId { get; set; }

    public List<string> GameSlugs { get; set; } = [];
    }
