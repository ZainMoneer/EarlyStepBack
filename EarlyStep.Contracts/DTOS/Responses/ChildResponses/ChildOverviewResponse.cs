using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.ChildResponses;

public class ChildOverviewResponse
    {
    public Guid Id { get; set; }

    public string FullName { get; set; }

    public int Age { get; set; }

    public Gender Gender { get; set; }


    public bool HasInitialAssessment { get; set; }

    public int ReportsCount { get; set; }

    public int TestsCompletedCount { get; set; }

    public int GamesCompletedCount { get; set; }

    }
