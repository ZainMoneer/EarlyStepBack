using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ReportRequests;
using EarlyStep.Contracts.DTOS.Requests.SpecialistRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/specialist")]
[Authorize(Roles = "أخصائي/ة")]
public class SpecialistController : ControllerBase
    {
    private readonly ISpecialistRepository _specialistRepository;
    private readonly IReportRepository _reportRepository;

    public SpecialistController(
        ISpecialistRepository specialistRepository, IReportRepository reportRepository)
        {
        _specialistRepository = specialistRepository;
        _reportRepository = reportRepository;

        }


    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        CancellationToken cancellationToken)
        {
        var specialistIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(specialistIdClaim, out var specialistId))
            {
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية الأخصائي."
                });
            }

        var result =
            await _specialistRepository.GetDashboardAsync(
                specialistId,
                cancellationToken);

        return Ok(result);
        }

    [HttpGet("children")]
    public async Task<IActionResult> GetChildren(
        CancellationToken cancellationToken)
        {
        var specialistIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(specialistIdClaim, out var specialistId))
            {
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية الأخصائي."
                });
            }

        var children =
            await _specialistRepository.GetChildrenAsync(
                specialistId,
                cancellationToken);

        return Ok(children);
        }
    [HttpGet("Reports")]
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

    [HttpPost("CreateReport")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> CreateReport(
        [FromBody] CreateReportRequest request,
        CancellationToken cancellationToken)
        {
        var specialistIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(specialistIdString, out var specialistId))
            {
            return Unauthorized(new
                {
                message = "المستخدم غير مصادق عليه."
                });
            }

        try
            {
            var report = await _reportRepository.CreateReportAsync(
                request,
                specialistId,
                cancellationToken);

            if (report is null)
                {
                return BadRequest(new
                    {
                    message = "لا يمكن إنشاء التقرير. تأكد من وجود الطفل وأن الأخصائي معين لهذا الطفل."
                    });
                }

            return Ok(report);
            }
        catch (InvalidOperationException ex)
            when (ex.Message == "يوجد تقرير لهذا الطفل بالفعل.")
            {
            return Conflict(new
                {
                message = ex.Message
                });
            }
        }


    [HttpPut("{reportId:guid}")]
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

    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers(
    CancellationToken cancellationToken)
        {
        var teachers = await _specialistRepository
            .GetTeachersAsync(cancellationToken);

        return Ok(teachers);
        }
    [HttpPost("assign-teacher")]
    public async Task<IActionResult> AssignTeacherToChildren(
        AssignTeacherRequest request,
        CancellationToken cancellationToken)
        {
        var specialistIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(specialistIdClaim, out var specialistId))
            {
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية الأخصائي."
                });
            }

        var result =
            await _specialistRepository.AssignOrChangeTeacherAsync(
                specialistId,
                request,
                cancellationToken);

        if (!result)
            {
            return BadRequest(new
                {
                message = "تعذر تعيين أو تغيير المعلم للأطفال."
                });
            }

        return Ok(new
            {
            message = "تم تعيين أو تغيير المعلم للأطفال بنجاح."
            });
        }

    }