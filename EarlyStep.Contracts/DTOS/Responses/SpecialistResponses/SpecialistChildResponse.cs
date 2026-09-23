namespace EarlyStep.Contracts.DTOS.Responses.SpecialistResponses;

public class SpecialistChildResponse
{
    public Guid Id { get; set; }

    public string FullName { get; set; }
    public Guid ParentId { get; set; }

    public string ParentName { get; set; }
    public int Age { get; set; }

    public string Gender { get; set; }

    public int ProgressPercentage { get; set; }
}