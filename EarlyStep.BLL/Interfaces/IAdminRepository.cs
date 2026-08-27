using EarlyStep.Contracts.DTOS.Requests.AdminRequests;
using EarlyStep.Contracts.DTOS.Responses.AdminResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IAdminRepository
    {


    Task<AdminDashboardResponse> GetDashboardAsync(
        CancellationToken cancellationToken = default);


    Task<AdminUsersResponse> GetUsersAsync(
        UserFilterRequest request,
        CancellationToken cancellationToken = default);

    Task<AdminUserDetailsResponse?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> AssignChildrenToSpecialistAsync(
        AssignChildrenToSpecialistRequest request,
        CancellationToken cancellationToken = default);


   
    }