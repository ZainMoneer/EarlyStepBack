using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.ActivityRequests;
using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/activities/{type}")]
public class ActivityController : ControllerBase
    {
    private readonly IActivityRepository _activityRepository;

    public ActivityController(IActivityRepository activityRepository)
        {
        _activityRepository = activityRepository;
        }

    private Guid CurrentAdminId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static ActivityType ParseType(string type)
        {
        return type.ToLower() switch
            {
                "games" => ActivityType.ألعاب,
                "tests" => ActivityType.اختبارات,
                _ => throw new ArgumentException("نوع النشاط غير صحيح. استخدم games أو tests.")
                };
        }

    // GET /api/activities/games?categoryId=...
    // GET /api/activities/tests?categoryId=...
    [HttpGet]
    public async Task<IActionResult> GetActivities(
        string type,
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
        {
        ActivityType activityType;
        try { activityType = ParseType(type); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }

        var activities = await _activityRepository.GetActivitiesAsync(
            activityType, categoryId, cancellationToken);

        return Ok(activities);
        }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetActivityById(
        string type,
        Guid id,
        CancellationToken cancellationToken)
        {
        ActivityType activityType;
        try { activityType = ParseType(type); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }

        var activity = await _activityRepository.GetActivityByIdAsync(
            id, activityType, cancellationToken);

        if (activity == null)
            return NotFound(new { message = "النشاط غير موجود." });

        return Ok(activity);
        }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(
        string type,
        CancellationToken cancellationToken)
        {
        ActivityType activityType;
        try { activityType = ParseType(type); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }

        var categories = await _activityRepository.GetActivityCategoriesAsync(
            activityType, cancellationToken);

        return Ok(categories);
        }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateActivity(
        string type,
        [FromBody] CreateActivityContentRequest request,   // ← رجعنا FromBody عادي
        CancellationToken cancellationToken)
        {
        ActivityType activityType;
        try { activityType = ParseType(type); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }

        try
            {
            var created = await _activityRepository.CreateActivityAsync(
                request, activityType, CurrentAdminId, cancellationToken);

            return CreatedAtAction(
                nameof(GetActivityById), new { type, id = created.Id }, created);
            }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return Forbid(ex.Message); }
        }

    [HttpPut("questions/{questionId:guid}")]
    public async Task<IActionResult> UpdateQuestion(
        Guid questionId,
        [FromBody] UpdateQuestionRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var updated = await _activityRepository.UpdateQuestionAsync(
                questionId,
                request, cancellationToken);

            if (updated == null)
                {
                return NotFound(new
                    {
                    message = "السؤال غير موجود."
                    });
                }

            return Ok(updated);
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        }


    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> DeleteActivity(
        string type,
        Guid id,
        CancellationToken cancellationToken)
        {
        ActivityType activityType;
        try { activityType = ParseType(type); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }

        var deleted = await _activityRepository.DeleteActivityAsync(
            id, activityType, cancellationToken);

        if (!deleted)
            return NotFound(new { message = "النشاط غير موجود." });

        return NoContent();
        }
    }