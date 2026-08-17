
namespace EarlyStep.Contracts.DTOS.Responses.SuperAdminResponses;

public class ChildAdminResponse
    {
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public string Gender { get; set; } = string.Empty;

    public Guid ParentId { get; set; }

    public string ParentName { get; set; } = string.Empty;
    }