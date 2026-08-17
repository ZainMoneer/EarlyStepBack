namespace EarlyStep.Contracts.DTOS.Responses.AdminResponses;

public class TestOptionResponse
    {
    public Guid Id { get; set; }

    public string OptionText { get; set; } = "";

    public bool IsCorrect { get; set; }

    }