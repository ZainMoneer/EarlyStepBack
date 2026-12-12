using System.Text.Json.Serialization;

namespace EarlyStep.Contracts.DTOS.Responses.SpecialistResponses;

public class SpecialistDashboardResponse
    {
    [JsonPropertyName("عددالأطفال الكلي")]
    public int TotalChildren { get; set; }

    [JsonPropertyName("عددالتقارير")]
    public int TotalReports { get; set; }


    [JsonPropertyName("childrenWithoutPlan")]
    public int ChildrenWithoutPlan { get; set; }

    [JsonPropertyName("childrenActivePlan")]
    public int ChildrenActivePlan { get; set; }

    [JsonPropertyName("childrenCompletedPlan")]
    public int ChildrenCompletedPlan { get; set; }
    }