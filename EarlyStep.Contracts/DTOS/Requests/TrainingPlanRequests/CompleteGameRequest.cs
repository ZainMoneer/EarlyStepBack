using EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

namespace EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;

// نتيجة لعبة من الخطة (الألعاب ما إلها أسئلة بقاعدة البيانات)
public class CompleteGameRequest
    {
    // النسبة 0-100 حسب شاشة نهاية اللعبة (اختياري)
    public int? Score { get; set; }

    // عدد المحاولات الصحيحة والكلية حسب اللعبة (اختياري)
    public int? CorrectCount { get; set; }

    public int? TotalCount { get; set; }

    public int? DurationSeconds { get; set; }

    // إجابات الطفل في كل جولة، أو أرقام شاشة النهاية للألعاب التي ليس فيها أسئلة (اختياري)
    public List<GameRoundAnswerDto>? Answers { get; set; }
    }
