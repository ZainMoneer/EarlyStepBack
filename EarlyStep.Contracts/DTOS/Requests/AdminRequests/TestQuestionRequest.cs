namespace EarlyStep.Contracts.DTOS.Requests.AdminRequests;

public class TestQuestionRequest
    {
    public string QuestionText { get; set; } = "";


    public List<TestOptionRequest> Options { get; set; } = [];
    }