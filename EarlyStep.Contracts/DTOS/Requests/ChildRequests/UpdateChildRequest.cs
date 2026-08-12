using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Requests.ChildRequests;

public class UpdateChildRequest
    {
    public string? FullName { get; set; }

    public DateTime? BirthDate { get; set; }

    public Gender? Gender { get; set; }
    }
