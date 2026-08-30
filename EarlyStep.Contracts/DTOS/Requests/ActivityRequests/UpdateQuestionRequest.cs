using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Http;

namespace EarlyStep.Contracts.DTOS.Requests.ActivityRequests;

public class UpdateQuestionRequest
    {
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionImageUrl { get; set; }


    public QuestionType Type { get; set; }

    public List<ActivityOptionRequest> Options { get; set; } = new();
    }