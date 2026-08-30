using EarlyStep.DAL.Model;

namespace EarlyStep.Contracts.DTOS.Responses.SpecialistResponse;


public class SpecialistChildResponse
    {
    public Guid Id { get; set; }

    public string FullName { get; set; }

    public DateTime BirthDate { get; set; }

    public Gender Gender { get; set; }

    public Guid ParentId { get; set; }

    public Guid? SpecialistId { get; set; }
    }