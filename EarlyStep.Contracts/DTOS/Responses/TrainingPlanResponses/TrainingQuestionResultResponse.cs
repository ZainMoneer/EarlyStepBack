using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class TrainingQuestionResultResponse
    {
    public Guid QuestionId { get; set; }

    public string? QuestionText { get; set; }
    public string? QuestionImageUrl { get; set; }

    public QuestionType Type { get; set; }

    public List<TrainingSelectedOptionResponse> SelectedOptions { get; set; } = [];

    public bool IsCorrect { get; set; }
    }