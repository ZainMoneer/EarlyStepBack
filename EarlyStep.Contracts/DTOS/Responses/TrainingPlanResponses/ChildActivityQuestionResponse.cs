using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class ChildActivityQuestionResponse
    {
    public Guid PlanQuestionId { get; set; }

    public Guid QuestionId { get; set; }

    public string? QuestionText { get; set; }

    public string? QuestionImageUrl { get; set; }

    public QuestionType Type { get; set; }

    public int Order { get; set; }

    public List<ChildQuestionOptionResponse> Options { get; set; } = [];
    }