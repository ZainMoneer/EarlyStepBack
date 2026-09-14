namespace EarlyStep.Contracts.DTOS.Requests.ReportRequests;

public class CreateReportRequest
    {
    public Guid ChildId { get; set; }

    public string Title { get; set; }

    public string Weaknesses { get; set; }
    public string Recommendations { get; set; }
    }