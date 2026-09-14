using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentQuestionResponse
    {
    public Guid Id { get; set; }

    public string QuestionText { get; set; } 

    public string? QuestionImageUrl { get; set; }

    public QuestionType Type { get; set; }

    public int Order { get; set; }

    public List<InitialAssessmentQuestionOptionResponse> Options { get; set; } = [];
    }