namespace EarlyStep.Contracts.DTOS.Responses.InitialAssessmentResponses;

public class InitialAssessmentCategoryDetailsResponse
    {
    public Guid Id { get; set; }

    public string Name { get; set; }

    public int Order { get; set; }

    public List<InitialAssessmentQuestionResponse> Questions { get; set; }
        = [];
    }