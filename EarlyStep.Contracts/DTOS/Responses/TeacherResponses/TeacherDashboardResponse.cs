using System.Text.Json.Serialization;

namespace EarlyStep.Contracts.DTOS.Responses.TeacherResponses;

public class TeacherDashboardResponse
{
    [JsonPropertyName("إجمالي الاطفال")]

    public int TotalChildren { get; set; }

    [JsonPropertyName("إجمالي الملاحظات")]

    public int TotalNotes { get; set; }

    // Client revision 2026-12-10: plan status of the teacher's children and the average plan
    // progress.
    [JsonPropertyName("childrenActivePlan")]
    public int ChildrenActivePlan { get; set; }

    [JsonPropertyName("childrenCompletedPlan")]
    public int ChildrenCompletedPlan { get; set; }

    // Completed plan activities out of all plan activities of the teacher's children (0–100).
    [JsonPropertyName("averagePlanProgress")]
    public int AveragePlanProgress { get; set; }
}