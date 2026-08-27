public class ActivityRequest
    {
    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public string Slug { get; set; } = "";

    public Guid CategoryId { get; set; }

    public int? QuestionCount { get; set; }
    }