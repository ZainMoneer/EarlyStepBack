using EarlyStep.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportRepository _reportRepository;

    public ReportsController(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }


    // All reports written by specialists — Admin can read them, not edit or delete (2026-12-10).
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllReports(
        CancellationToken cancellationToken)
    {
        var reports =
            await _reportRepository.GetAllReportsAsync(
                cancellationToken);

        return Ok(reports);
    }

    [HttpGet("child/{childId:guid}")]
    public async Task<IActionResult> GetReportByChildId(
        Guid childId,
        CancellationToken cancellationToken)
    {
        var report =
            await _reportRepository.GetReportByChildIdAsync(
                childId,
                cancellationToken);

        if (report == null)
        {
            return NotFound(new
            {
                message = " لا يوجد تقرير ."
            });
        }

        return Ok(report);
    }

    [HttpGet("{reportId:guid}/download")]
    public async Task<IActionResult> DownloadReport(
    Guid reportId,
    CancellationToken cancellationToken)
    {
        var pdf =
            await _reportRepository.DownloadReportAsync(
                reportId,
                cancellationToken);

        if (pdf == null)
        {
            return NotFound(new
            {
                message = "التقرير غير موجود."
            });
        }

        return File(
            pdf,
            "application/pdf",
            $"Report-{reportId}.pdf");
    }
}