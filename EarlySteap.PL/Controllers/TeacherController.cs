
using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TeacherRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeacherController : ControllerBase
    {
    private readonly ITeacherRepository _teacherRepository;

    public TeacherController(
        ITeacherRepository teacherRepository)
        {
        _teacherRepository = teacherRepository;
        }



    [HttpGet("dashboard")]
    [Authorize(Roles = "معلم/ة")]
    public async Task<IActionResult> GetDashboard(
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        if (teacherId is null)
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المعلم من التوكن."
                });

        var result = await _teacherRepository
            .GetDashboardAsync(
                teacherId.Value,
                cancellationToken);

        return Ok(result);
        }



    [HttpGet("children")]
    [Authorize(Roles = "معلم/ة")]
    public async Task<IActionResult> GetChildren(
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        if (teacherId is null)
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المعلم من التوكن."
                });

        var result = await _teacherRepository
            .GetChildrenAsync(
                teacherId.Value,
                cancellationToken);

        return Ok(result);
        }

    [HttpGet("children/{childId:guid}/feedbacks")]
    [Authorize(Roles = "أخصائي/ة,معلم/ة")]
    public async Task<IActionResult> GetChildFeedbacks(
        Guid childId,
        CancellationToken cancellationToken)
        {
        var currentUserId = GetUserId();

        if (currentUserId is null)
            {
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المستخدم من التوكن."
                });
            }

        var isSpecialist = User.IsInRole("أخصائي/ة");

        try
            {
            var feedbacks = await _teacherRepository.GetChildFeedbacksAsync(
                currentUserId.Value,
                childId,
                isSpecialist,
                cancellationToken);

            return Ok(feedbacks);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new
                {
                message = ex.Message
                });
            }
        }

    [HttpGet("notes/{noteId:guid}")]
    [Authorize(Roles = "أخصائي/ة,معلم/ة")]
    public async Task<IActionResult> GetFeedbackById(
    Guid noteId,
    CancellationToken cancellationToken)
        {
        var currentUserId = GetUserId();

        if (currentUserId is null)
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المستخدم من التوكن."
                });

        var isSpecialist = User.IsInRole("أخصائي/ة");

        var result = await _teacherRepository.GetFeedbackByIdAsync(
            currentUserId.Value,
            noteId,
            isSpecialist,
            cancellationToken);

        if (result is null)
            return NotFound(new
                {
                message = "الملاحظة غير موجودة أو ليس لديك صلاحية لعرضها."
                });

        return Ok(result);
        }





    [HttpPost("children/{childId:guid}/notes")]
    [Authorize(Roles = "معلم/ة")]
    public async Task<IActionResult> CreateFeedback(
        Guid childId,
        [FromBody] CreateTrainingPlanFeedbackRequest request,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        if (teacherId is null)
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المعلم من التوكن."
                });

        try
            {
            var result = await _teacherRepository
                .CreateFeedbackAsync(
                    teacherId.Value,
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



    [HttpPut("notes/{noteId:guid}")]
    [Authorize(Roles = "معلم/ة")]
    public async Task<IActionResult> UpdateFeedback(
        Guid noteId,
        [FromBody] UpdateTrainingPlanFeedbackRequest request,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        if (teacherId is null)
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المعلم من التوكن."
                });

        var result = await _teacherRepository
            .UpdateFeedbackAsync(
                teacherId.Value,
                noteId,
                request,
                cancellationToken);

        if (!result)
            return NotFound(new
                {
                message = "الملاحظة غير موجودة."
                });

        return Ok(new
            {
            message = "تم تعديل الملاحظة بنجاح."
            });
        }


    [HttpDelete("notes/{noteId:guid}")]
    [Authorize(Roles = "معلم/ة")]
    public async Task<IActionResult> DeleteFeedback(
        Guid noteId,
        CancellationToken cancellationToken)
        {
        var teacherId = GetUserId();

        if (teacherId is null)
            return Unauthorized(new
                {
                message = "تعذر تحديد هوية المعلم من التوكن."
                });

        var result = await _teacherRepository
            .DeleteFeedbackAsync(
                teacherId.Value,
                noteId,
                cancellationToken);

        if (!result)
            return NotFound(new
                {
                message = "الملاحظة غير موجودة."
                });

        return Ok(new
            {
            message = "تم حذف الملاحظة بنجاح."
            });
        }



    private Guid? GetUserId()
        {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out var id)
            ? id
            : null;
        }
    }
