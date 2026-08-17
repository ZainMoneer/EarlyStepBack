namespace EarlyStep.Contracts.DTOS.Requests.AdminRequests;

public class TestOptionRequest
    {
    public string OptionText { get; set; } = "";

    public bool IsCorrect { get; set; }

    public int Order { get; set; }
    }