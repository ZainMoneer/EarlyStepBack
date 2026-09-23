using System.Text.Json.Serialization;

namespace EarlyStep.Contracts.DTOS.Responses.TeacherResponses;

public class TeacherDashboardResponse
{
    [JsonPropertyName("إجمالي الاطفال")]

    public int TotalChildren { get; set; }

    [JsonPropertyName("إجمالي الملاحظات")]

    public int TotalNotes { get; set; }
}