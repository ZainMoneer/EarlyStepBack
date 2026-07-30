namespace EarlyStep.DAL.Model;
//هذا يمثل نتيجة كل لعبة أو مهارة داخل التقييم.
public class InitialAssessmentActivity
    {
    public Guid Id { get; set; }

    public Guid InitialAssessmentId { get; set; }
    public InitialAssessment? InitialAssessment { get; set; }

    public Guid ActivityId { get; set; }
    public Activity? Activity { get; set; }

    public int Score { get; set; }
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public int ResponseTimeSeconds { get; set; }

    }
/*يعني:
الطفل ممكن  له تقييم أولي واحد، .
التقييم الواحد يحتوي على 4 ألعاب.
كل لعبة لها نتيجتها الخاصة.
نفس اللعبة تستخدم مع أطفال كثيرين.

 * 
 */