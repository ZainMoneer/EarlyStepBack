// لعبة جاهزة (من كود الواجهة) اختارها الأدمن داخل تصنيف في التقييم الأولي.
// GameSlug هو اسم اللعبة في الواجهة مثل "number-tracing".

namespace EarlyStep.DAL.Model;

public class InitialAssessmentSelectedGame
    {
    public Guid Id { get; set; }

    public Guid InitialAssessmentConfigId { get; set; }
    public InitialAssessmentConfig InitialAssessmentConfig { get; set; }

    public string GameSlug { get; set; }

    public int Order { get; set; }
    }
