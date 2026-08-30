

namespace EarlyStep.Contracts.DTOS.Requests.ActivityRequests;


public class CreateActivityContentRequest
    {
    public string Title { get; set; }
    public string? Description { get; set; }
    public string Slug { get; set; }
    public Guid CategoryId { get; set; }

    public List<ActivityQuestionRequest> Questions { get; set; } = [];
    }
