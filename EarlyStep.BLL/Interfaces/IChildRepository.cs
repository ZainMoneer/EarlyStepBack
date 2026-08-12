using EarlyStep.Contracts.DTOS.Requests.ChildRequests;
using EarlyStep.Contracts.DTOS.Responses.ChildResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IChildRepository
    {
    Task<List<ChildResponse>> GetMyChildrenAsync(Guid parentId, CancellationToken cancellationToken = default);

    Task<ChildResponse> CreateAsync(Guid parentId, CreateChildRequest request, CancellationToken cancellationToken = default);

    Task<ChildResponse?> UpdateAsync(Guid childId, Guid parentId, UpdateChildRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid childId, Guid parentId, CancellationToken cancellationToken = default);

    Task<ChildOverviewResponse?> GetOverviewAsync(Guid childId, Guid requesterId, CancellationToken cancellationToken = default);
    }
// CRUD 
