using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class ChildActivityResponse
    {
    public Guid PlanActivityId { get; set; }

    public Guid ActivityId { get; set; }

    public string Title { get; set; }

    public string? IconUrl { get; set; }

    public ActivityType Type { get; set; }

    public bool IsCompleted { get; set; }
    }