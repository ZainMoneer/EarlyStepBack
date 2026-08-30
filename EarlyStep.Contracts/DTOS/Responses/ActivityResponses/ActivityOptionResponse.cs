
namespace EarlyStep.Contracts.DTOS.Responses.AdminResponses;

public class ActivityOptionResponse
    {
    public Guid Id { get; set; }
    public string? OptionText { get; set; }
    public string? OptionImageUrl { get; set; }
    public bool IsCorrect { get; set; }
    public int? CorrectOrder { get; set; }   // يظهر بس لو Type = Sequence
    public string? PairKey { get; set; }     // يظهر بس لو Type = Matching
    }