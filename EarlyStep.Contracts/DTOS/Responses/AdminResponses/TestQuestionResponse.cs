namespace EarlyStep.Contracts.DTOS.Responses.AdminResponses;

public class TestQuestionResponse
    {
    public Guid Id { get; set; }

    public string QuestionText { get; set; } = "";


    public List<TestOptionResponse> Options { get; set; } = [];
    }