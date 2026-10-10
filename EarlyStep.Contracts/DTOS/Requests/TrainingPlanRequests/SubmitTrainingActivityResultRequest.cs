using System.ComponentModel.DataAnnotations;

namespace EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;

public class SubmitTrainingActivityResultRequest
    {
    [Range(0, int.MaxValue)]
    public int CorrectAnswers { get; set; }

    [Range(0, int.MaxValue)]
    public int WrongAnswers { get; set; }

    [Range(0, double.MaxValue)]
    public double DurationSeconds { get; set; }
    }