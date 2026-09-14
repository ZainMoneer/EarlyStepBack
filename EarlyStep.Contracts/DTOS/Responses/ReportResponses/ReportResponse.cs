namespace EarlyStep.Contracts.DTOS.Responses.ReportResponses;

public class ReportResponse
    {
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }

    public string ChildName { get; set; }

    public Guid SpecialistId { get; set; }

    public string SpecialistName { get; set; }

    public string Title { get; set; }

    public string Weaknesses { get; set; }

    public string Recommendations { get; set; }

    public DateTime CreatedAt { get; set; }
    }