using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Requests.ActivityRequests;

public class ActivityQuestionRequest
    {
    public string QuestionText { get; set; }
    public string? QuestionImageUrl { get; set; }

    public QuestionType Type { get; set; }
    public List<ActivityOptionRequest> Options { get; set; } = [];
    }
