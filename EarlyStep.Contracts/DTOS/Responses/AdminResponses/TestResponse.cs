namespace EarlyStep.Contracts.DTOS.Responses.AdminResponses;

public class TestResponse
    {
    public Guid Id { get; set; }

    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public string Slug { get; set; } = "";

    public Guid CategoryId { get; set; }

    public string CategoryName { get; set; } = "";

    public int QuestionCount { get; set; }

    public Guid CreatedById { get; set; }

    public string CreatedByName { get; set; } = "";

    public List<TestQuestionResponse> Questions { get; set; } = [];
    }