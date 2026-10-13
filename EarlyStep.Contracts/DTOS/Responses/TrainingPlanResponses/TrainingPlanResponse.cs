using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;

public class TrainingPlanResponse
    {
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public string ChildName { get; set; }

    public Guid SpecialistId { get; set; }
    public string SpecialistName { get; set; }

    public Guid? TeacherId { get; set; }
    public string? TeacherName { get; set; }

    public TrainingPlanStatus Status { get; set; }
    public int Progress { get; set; }
    public List<TrainingPlanActivityResponse> Activities { get; set; } = [];
    }