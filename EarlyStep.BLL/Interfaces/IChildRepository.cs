using EarlyStep.Contracts.DTOS.Requests.ChildRequests;
using EarlyStep.Contracts.DTOS.Responses.ChildResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IChildRepository
    {
    // CRUD  , Create Update Delete Read
    Task<List<ChildResponse>> GetMyChildrenAsync(Guid parentId, CancellationToken cancellationToken = default);

    Task<ChildResponse> CreateAsync(Guid parentId, CreateChildRequest request, CancellationToken cancellationToken = default);

    Task<ChildResponse?> UpdateAsync(Guid childId, Guid parentId, UpdateChildRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid childId, Guid parentId, CancellationToken cancellationToken = default);


    // بيانات الطفل + أعداد الملخص
    Task<ChildDetailsResponse?> GetByIdAsync(Guid childId, Guid parentId, CancellationToken cancellationToken = default);


    // تقارير الطفل
    Task<ChildReportsResponse> GetReportsAsync(Guid childId, CancellationToken cancellationToken = default);

    Task<ReportDetailsResponse?> GetReportDetailsAsync(Guid childId, Guid reportId, CancellationToken cancellationToken = default);


    // actvity
    Task<ChildActivitiesResponse> GetAssignedGamesAsync(Guid childId, CancellationToken cancellationToken = default);

    Task<ChildActivitiesResponse> GetAssignedTestsAsync(Guid childId, CancellationToken cancellationToken = default);
    }


