namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class CategoryResultDto
    {
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }

    public int Percentage { get; set; }

    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }

    public List<AssessmentQuestionDetailDto> Questions { get; set; } = new();

    public List<AssessmentGameResultDto> Games { get; set; } = new();
    }