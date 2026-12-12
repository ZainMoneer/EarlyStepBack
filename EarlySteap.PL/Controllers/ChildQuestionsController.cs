using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ChildQuestionRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

/*
 * أسئلة نعم/لا من الأخصائي لمعلم الطفل.
 * الأخصائي يضيف ويعدّل ويحذف، المعلم يجيب بنعم أو لا مع ملاحظة اختيارية، وكلاهما يقرأ.
 */
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChildQuestionsController : ControllerBase
    {
    private readonly IChildQuestionRepository _repository;

    public ChildQuestionsController(IChildQuestionRepository repository)
        {
        _repository = repository;
        }

    [HttpGet("children/{childId:guid}")]
    [Authorize(Roles = "أخصائي/ة,معلم/ة")]
    public async Task<IActionResult> GetForChild(Guid childId, CancellationToken cancellationToken)
        {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized(new { message = "تعذر تحديد هوية المستخدم من التوكن." });

        try
            {
            var result = await _repository.GetForChildAsync(
                userId.Value, childId, User.IsInRole("أخصائي/ة"), cancellationToken);
            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new { message = ex.Message });
            }
        }

    [HttpPost("children/{childId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> Create(
        Guid childId, [FromBody] CreateChildQuestionRequest request, CancellationToken cancellationToken)
        {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized(new { message = "تعذر تحديد هوية الأخصائي من التوكن." });

        try
            {
            var result = await _repository.CreateAsync(userId.Value, childId, request, cancellationToken);
            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new { message = ex.Message });
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new { message = ex.Message });
            }
        catch (InvalidOperationException ex)
            {
            return Conflict(new { message = ex.Message });
            }
        }

    [HttpPut("{questionId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> Update(
        Guid questionId, [FromBody] UpdateChildQuestionRequest request, CancellationToken cancellationToken)
        {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized(new { message = "تعذر تحديد هوية الأخصائي من التوكن." });

        try
            {
            var result = await _repository.UpdateAsync(userId.Value, questionId, request, cancellationToken);
            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new { message = ex.Message });
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new { message = ex.Message });
            }
        }

    [HttpPut("{questionId:guid}/answer")]
    [Authorize(Roles = "معلم/ة")]
    public async Task<IActionResult> Answer(
        Guid questionId, [FromBody] AnswerChildQuestionRequest request, CancellationToken cancellationToken)
        {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized(new { message = "تعذر تحديد هوية المعلم من التوكن." });

        try
            {
            var result = await _repository.AnswerAsync(userId.Value, questionId, request, cancellationToken);
            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new { message = ex.Message });
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new { message = ex.Message });
            }
        }

    [HttpDelete("{questionId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> Delete(Guid questionId, CancellationToken cancellationToken)
        {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized(new { message = "تعذر تحديد هوية الأخصائي من التوكن." });

        try
            {
            await _repository.DeleteAsync(userId.Value, questionId, cancellationToken);
            return Ok(new { message = "تم حذف السؤال." });
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new { message = ex.Message });
            }
        }

    private Guid? GetUserId()
        {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userId, out var id) ? id : null;
        }
    }
