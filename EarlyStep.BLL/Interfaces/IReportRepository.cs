using EarlyStep.Contracts.DTOS.Requests.ReportRequests;
using EarlyStep.Contracts.DTOS.Responses.ReportResponses;

namespace EarlyStep.BLL.Interfaces;

public interface IReportRepository
    {
    Task<ReportResponse?> CreateReportAsync(
        CreateReportRequest request,
        Guid specialistId,
        CancellationToken cancellationToken = default);

    Task<ReportResponse?> GetReportByIdAsync(
        Guid reportId,
        CancellationToken cancellationToken = default);

    Task<ReportResponse?> GetReportByChildIdAsync(
        Guid childId,
        CancellationToken cancellationToken = default);

    Task<List<ReportResponse>> GetMyReportsAsync(
        Guid specialistId,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateReportAsync(
        Guid reportId,
        UpdateReportRequest request,
        Guid specialistId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteReportAsync(
        Guid reportId,
        Guid specialistId,
        CancellationToken cancellationToken = default);

    Task<byte[]?> DownloadReportAsync(
        Guid reportId,
        CancellationToken cancellationToken = default);
    }