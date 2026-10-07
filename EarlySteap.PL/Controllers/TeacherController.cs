using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TeacherRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "معلم/ة")]
public class TeacherController : ControllerBase
    {
    private readonly ITeacherRepository _teacherRepository;

    public TeacherController(
        ITeacherRepository teacherRepository)
        {
        _teacherRepository = teacherRepository;
        }


    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.GetDashboardAsync(
                teacherId,
                cancellationToken);

        return Ok(result);
        }


    [HttpGet("children")]
    public async Task<IActionResult> GetChildren(
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.GetChildrenAsync(
                teacherId,
                cancellationToken);

        return Ok(result);
        }

    [HttpGet("feedbacks")]
    public async Task<IActionResult> GetFeedbacks(
    CancellationToken cancellationToken)
        {
        var teacherId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var feedbacks = await _teacherRepository
            .GetFeedbacksAsync(
                teacherId,
                cancellationToken);

        return Ok(feedbacks);
        }

    [HttpGet("notes/{noteId}")]
    public async Task<IActionResult> GetFeedbackById(
        Guid noteId,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.GetFeedbackByIdAsync(
                teacherId,
                noteId,
                cancellationToken);

        if (result == null)
            {
            return NotFound(new
                {
                message = "الملاحظة غير موجودة."
                });
            }

        return Ok(result);
        }

    [HttpPost("children/{childId}/notes")]
    public async Task<IActionResult> CreateFeedback(
        Guid childId,
        [FromBody] CreateTrainingPlanFeedbackRequest request,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        try
            {
            var result =
                await _teacherRepository.CreateFeedbackAsync(
                    teacherId,
                    childId,
                    request,
                    cancellationToken);

            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new
                {
                message = ex.Message
                });
            }
        }


    [HttpPut("notes/{noteId}")]
    public async Task<IActionResult> UpdateFeedback(
        Guid noteId,
        [FromBody] UpdateTrainingPlanFeedbackRequest request,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.UpdateFeedbackAsync(
                teacherId,
                noteId,
                request,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message = "الملاحظة غير موجودة."
                });
            }

        return Ok(new
            {
            message = "تم تعديل الملاحظة بنجاح."
            });
        }


    [HttpDelete("notes/{noteId}")]
    public async Task<IActionResult> DeleteFeedback(
        Guid noteId,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.DeleteFeedbackAsync(
                teacherId,
                noteId,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message = "الملاحظة غير موجودة."
                });
            }

        return Ok(new
            {
            message = "تم حذف الملاحظة بنجاح."
            });
        }


    private Guid GetUserId()
        {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return Guid.Parse(userId!);
        }
    }