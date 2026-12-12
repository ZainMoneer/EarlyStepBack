namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

// جولة واحدة من لعبة في الخطة التدريبية: السؤال، إجابة الطفل، الصحيحة، وعدد المحاولات.
// الألعاب التي ليس فيها أسئلة ترسل أرقام شاشة النهاية (مثل «محاولات غير صحيحة») كصفوف.
public class GameRoundAnswerDto
    {
    public string Prompt { get; set; } = string.Empty;

    public string? ChildAnswer { get; set; }

    public string? CorrectAnswer { get; set; }

    public bool? IsCorrect { get; set; }

    // عدد المحاولات في هذه الجولة (اختياري)
    public int? Attempts { get; set; }
    }
