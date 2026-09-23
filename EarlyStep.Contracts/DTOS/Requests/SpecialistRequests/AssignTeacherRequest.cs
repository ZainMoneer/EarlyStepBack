namespace EarlyStep.Contracts.DTOS.Requests.SpecialistRequests;

public class AssignTeacherRequest
{
    public Guid TeacherId { get; set; }

    public List<Guid> ChildIds { get; set; } = new();
}