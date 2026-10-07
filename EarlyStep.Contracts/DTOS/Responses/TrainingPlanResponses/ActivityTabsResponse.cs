namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class ActivityTabsResponse
    {
    public int GamesCount { get; set; }

    public int TestsCount { get; set; }

    public int TotalCount => GamesCount + TestsCount;
    }