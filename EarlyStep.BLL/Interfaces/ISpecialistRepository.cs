using EarlyStep.Contracts.DTOS.Responses.SpecialistResponse;

namespace EarlyStep.BLL.Interfaces;

public interface ISpecialistRepository
    {
    Task<SpecialistDashboardResponse> GetDashboardAsync(
    Guid specialistId,
    CancellationToken cancellationToken = default);
    }

