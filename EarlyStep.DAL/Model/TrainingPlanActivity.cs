
namespace EarlyStep.DAL.Model;

//هذا جدول الربط بين الخطة وبين الألعاب والاختبارات التي اختارها الأخصائي.
// EX : child :Ahmad , teacher sara , and assign game and test
public class TrainingPlanActivity
    {
    public Guid Id { get; set; }

    public Guid TrainingPlanId { get; set; }
    public TrainingPlan TrainingPlan { get; set; } 

    public Guid ActivityId { get; set; }
    public Activity Activity { get; set; } 

    public int Order { get; set; }


    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ActivityAttempt> Attempts{ get; set; } = [];
    }