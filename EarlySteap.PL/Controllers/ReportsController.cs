using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ReportRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

    [HttpPost]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> CreateReport(
      [FromBody] CreateReportRequest request,
        CancellationToken cancellationToken)
        {
        var specialistIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(
                specialistIdString,
                out var specialistId))
            {
            return Unauthorized(new
                {
                message = "المستخدم غير مصرح له."
                });
            }

        var report =
            await _reportRepository.CreateReportAsync(
                request,
                specialistId,
                cancellationToken);

        if (report == null)
            {
            return BadRequest(new
                {
                message =
                    "لا يمكن إنشاء التقرير. تأكدي من وجود الطفل وأن الأخصائي معين لهذا الطفل."
                });
            }

        return Ok(report);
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
                message = "لا يوجد تقرير لهذا الطفل."
                });
            }

        return Ok(report);
        }

    [HttpGet("my")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> GetMyReports(
        CancellationToken cancellationToken)
        {
        var specialistIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(
                specialistIdString,
                out var specialistId))
            {
            return Unauthorized(new
                {
                message = "المستخدم غير مصرح له."
                });
            }

        var reports =
            await _reportRepository.GetMyReportsAsync(
                specialistId,
                cancellationToken);

        return Ok(reports);
        }
    [HttpGet("{reportId:guid}")]
    public async Task<IActionResult> GetReportById(
    Guid reportId,
    CancellationToken cancellationToken)
        {
        var report = await _reportRepository.GetReportByIdAsync(
            reportId,
            cancellationToken);

        if (report == null)
            {
            return NotFound(new
                {
                message = "التقرير غير موجود."
                });
            }

        return Ok(report);
        }

    [HttpPut("{reportId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> UpdateReport(
        Guid reportId,
       [FromForm] UpdateReportRequest request,
        CancellationToken cancellationToken)
        {
        var specialistIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(
                specialistIdString,
                out var specialistId))
            {
            return Unauthorized(new
                {
                message = "المستخدم غير مصرح له."
                });
            }

        var updated =
            await _reportRepository.UpdateReportAsync(
                reportId,
                request,
                specialistId,
                cancellationToken);

        if (!updated)
            {
            return NotFound(new
                {
                message = "التقرير غير موجود أو لا تملكين صلاحية تعديله."
                });
            }

        return Ok(new
            {
            message = "تم تعديل التقرير بنجاح."
            });
        }

    [HttpDelete("{reportId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> DeleteReport(
        Guid reportId,
        CancellationToken cancellationToken)
        {
        var specialistIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(
                specialistIdString,
                out var specialistId))
            {
            return Unauthorized(new
                {
                message = "المستخدم غير مصرح له."
                });
            }

        var deleted =
            await _reportRepository.DeleteReportAsync(
                reportId,
                specialistId,
                cancellationToken);

        if (!deleted)
            {
            return NotFound(new
                {
                message = "التقرير غير موجود."
                });
            }

        return Ok(new
            {
            message = "تم حذف التقرير بنجاح."
            });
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