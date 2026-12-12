using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class ChildActivityDetailsResponse
    {
    public Guid PlanActivityId { get; set; }

    public Guid ActivityId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? IconUrl { get; set; }

    // مفتاح اللعبة بالكود (عشان تفتح اللعبة الصح)
    public string? Slug { get; set; }

    public ActivityType Type { get; set; }

    public bool IsCompleted { get; set; }

    public List<ChildActivityQuestionResponse> Questions { get; set; } = [];
    }