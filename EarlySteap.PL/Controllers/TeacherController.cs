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



    [HttpGet("notes/{noteId}")]
    public async Task<IActionResult> GetNoteById(
        Guid noteId,
        CancellationToken cancellationToken)
    {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.GetNoteByIdAsync(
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
    public async Task<IActionResult> CreateNote(
        Guid childId,
        [FromBody] CreateTeacherNoteRequest request,
        CancellationToken cancellationToken)
    {
        var teacherId = GetUserId();

        try
        {
            var result =
                await _teacherRepository.CreateNoteAsync(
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
    public async Task<IActionResult> UpdateNote(
        Guid noteId,
        [FromBody] UpdateTeacherNoteRequest request,
        CancellationToken cancellationToken)
    {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.UpdateNoteAsync(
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
    public async Task<IActionResult> DeleteNote(
        Guid noteId,
        CancellationToken cancellationToken)
    {
        var teacherId = GetUserId();

        var result =
            await _teacherRepository.DeleteNoteAsync(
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