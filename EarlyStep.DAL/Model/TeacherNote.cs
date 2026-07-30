using EarlyStep.DAL.Model;

public class TeacherNote
    {
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child Child { get; set; }


    public Guid TeacherId { get; set; }
    public ApplicationUser Teacher { get; set; }

    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    }