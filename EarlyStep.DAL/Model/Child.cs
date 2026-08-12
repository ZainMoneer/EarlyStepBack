namespace EarlyStep.DAL.Model;

public enum Gender
    {
    ولد,
    بنت
    }

public class Child
    {
    public Guid Id { get; set; }


    public string FullName { get; set; }
    public DateTime BirthDate { get; set; }
    public Gender Gender { get; set; }

    public Guid ParentId { get; set; }
    public ApplicationUser Parent { get; set; }


    public Guid? SpecialistId { get; set; }
    public ApplicationUser? Specialist { get; set; }

    public InitialAssessment? InitialAssessment { get; set; }

    public ICollection<Report> Reports { get; set; } = [];
    public ICollection<TrainingPlan> TrainingPlans { get; set; } = [];
    public ICollection<TeacherNote> TeacherNotes { get; set; } = [];
    }
