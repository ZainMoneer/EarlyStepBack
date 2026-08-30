
namespace EarlyStep.Contracts.DTOS.Responses.SpecialistResponse;

public class SpecialistDashboardResponse
    {
    public int TotalChildren { get; set; }

    public int ChildrenWithoutPlan { get; set; }

    public int ActivePlans { get; set; }

    public int TotalReports { get; set; }
    }