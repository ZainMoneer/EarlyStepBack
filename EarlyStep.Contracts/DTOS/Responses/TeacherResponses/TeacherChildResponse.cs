namespace EarlyStep.Contracts.DTOS.Responses.TeacherResponses;

public class TeacherChildResponse
{
    public Guid Id { get; set; }

    public string FullName { get; set; }

    public int Age { get; set; }

    public string Gender { get; set; }

    // Client revision 2026-12-10: the teacher's child file names the parent and the specialist.
    public string? ParentName { get; set; }

    public string? SpecialistName { get; set; }
}