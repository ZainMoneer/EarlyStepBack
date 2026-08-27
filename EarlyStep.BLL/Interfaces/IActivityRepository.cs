
using EarlyStep.Contracts.DTOS.Requests.AdminRequests;
using EarlyStep.Contracts.DTOS.Responses.AdminResponses;
using EarlyStep.Contracts.DTOS.Responses.CategoryResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IActivityRepository
    {

    Task<List<AdminActivityResponse>> GetGamesAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default);

    Task<AdminActivityResponse?> GetGameByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<CategoryResponse>> GetGameCategoriesAsync(
 CancellationToken cancellationToken = default);
    Task<AdminActivityResponse> CreateGameAsync(
        ActivityRequest request,
        Guid adminId,
        CancellationToken cancellationToken = default);

    Task<AdminActivityResponse?> UpdateGameAsync(
        Guid id,
        ActivityRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteGameAsync(
        Guid id,
        CancellationToken cancellationToken = default);



    Task<List<TestResponse>> GetTestsAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default);

    Task<TestResponse?> GetTestByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<List<CategoryResponse>> GetTestCategoriesAsync(
           CancellationToken cancellationToken = default);
    Task<TestResponse> CreateTestAsync(
        CreateTestRequest request,
        Guid adminId,
        CancellationToken cancellationToken = default);

    Task<TestResponse?> UpdateTestAsync(
        Guid id,
        CreateTestRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteTestAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    }

