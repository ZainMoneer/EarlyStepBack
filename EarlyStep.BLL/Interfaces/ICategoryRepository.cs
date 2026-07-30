using EarlyStep.Contracts.DTOS.Requests.CategoryRequests;
using EarlyStep.Contracts.DTOS.Responses.CategoryResponses;

namespace EarlyStep.BLL.Interfaces;

public interface ICategoryRepository
    {
    Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    }
