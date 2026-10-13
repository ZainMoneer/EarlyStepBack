
namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class AssessmentQuestionDetailDto
    {
    public Guid QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;

    public string QuestionType { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }

    // خيارات الطفل بالترتيب الذي اختارها فيه
    public List<AssessmentAnswerOptionDto> ChildAnswers { get; set; } = new();

    // الخيارات الصحيحة، بترتيبها الصحيح
    public List<AssessmentAnswerOptionDto> CorrectAnswers { get; set; } = new();
    }