namespace EarlyStep.Contracts.DTOS.Requests.ActivityRequests;

public class ActivityOptionRequest
    {
    public string? OptionText { get; set; }
    public string? OptionImageUrl { get; set; }
    public int Order { get; set; }
    public bool IsCorrect { get; set; }
    public int? CorrectOrder { get; set; }   // ← جديد، لنمط Sequence بس
    public string? PairKey { get; set; }     // ← جديد، لنمط Matching بس
    }