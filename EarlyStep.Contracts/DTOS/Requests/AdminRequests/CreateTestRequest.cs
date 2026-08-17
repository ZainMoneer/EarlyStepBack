namespace EarlyStep.Contracts.DTOS.Requests.AdminRequests;

public class CreateTestRequest
    {
    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public string Slug { get; set; } = "";

    public Guid CategoryId { get; set; }

    public List<TestQuestionRequest> Questions { get; set; } = [];
    }