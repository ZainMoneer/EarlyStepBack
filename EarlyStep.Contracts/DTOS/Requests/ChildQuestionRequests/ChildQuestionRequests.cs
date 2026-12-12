namespace EarlyStep.Contracts.DTOS.Requests.ChildQuestionRequests;

public class CreateChildQuestionRequest
    {
    public string Text { get; set; }
    }

public class UpdateChildQuestionRequest
    {
    public string Text { get; set; }
    }

public class AnswerChildQuestionRequest
    {
    public bool Answer { get; set; }

    /// <summary>ملاحظة إضافية اختيارية (حتى 500 حرف).</summary>
    public string? Note { get; set; }
    }
