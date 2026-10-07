using EarlyStep.Contracts.DTOS.Requests.SpecialistRequests;
using EarlyStep.Contracts.DTOS.Responses.SpecialistResponses;

namespace EarlyStep.BLL.Interfaces;

public interface ISpecialistRepository
    {
    Task<SpecialistDashboardResponse>
        GetDashboardAsync(
            Guid specialistId,
            CancellationToken cancellationToken = default);

    Task<List<SpecialistChildResponse>>
        GetChildrenAsync(
            Guid specialistId,
            CancellationToken cancellationToken = default);

    Task<bool> AssignTeacherToChildAsync(
        Guid specialistId,
        AssignTeacherRequest request,
        CancellationToken cancellationToken = default);

    Task<List<TeacherResponse>>
        GetTeachersAsync(
            CancellationToken cancellationToken = default);
    }