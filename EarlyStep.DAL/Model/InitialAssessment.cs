namespace EarlyStep.DAL.Model;

// هاد لكلاس بشمل الواجهة لما الطفل يخلص من التقييم الاولي

public class InitialAssessment
    {
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child Child { get; set; }


    public double OverallScore { get; set; }
    public ICollection<InitialAssessmentActivity> Results { get; set; } = [];
    }    