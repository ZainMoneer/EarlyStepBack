using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.TrainingPlanRequests;
using EarlyStep.Contracts.DTOS.Responses.TrainingPlanResponses;
using EarlyStep.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrainingPlanController : ControllerBase
    {
    private readonly ITrainingPlanRepository _trainingPlanRepository;

    public TrainingPlanController(
        ITrainingPlanRepository trainingPlanRepository)
        {
        _trainingPlanRepository = trainingPlanRepository;
        }

    [HttpGet("specialist/children/{childId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> GetChildTrainingPlan(
        Guid childId,
        CancellationToken cancellationToken)
        {
        var specialistId = GetCurrentUserId();

        if (specialistId is null)
            return Unauthorized(new
                {
                message = "المستخدم غير مصادق عليه."
                });

        var plan = await _trainingPlanRepository
            .GetChildTrainingPlanAsync(
                specialistId.Value,
                childId,
                cancellationToken);

        if (plan is null)
            return NotFound(new
                {
                message = "لا توجد خطة تدريبية لهذا الطفل."
                });

        return Ok(plan);
        }

    [HttpGet("specialist/children/{childId:guid}/available-activities")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> GetAvailableActivitiesForChild(
        Guid childId,
        [FromQuery] string? type = null,
        CancellationToken cancellationToken = default)
        {
        var specialistId = GetCurrentUserId();

        if (specialistId is null)
            return Unauthorized(new
                {
                message = "المستخدم غير مصادق عليه."
                });

        ActivityType? activityType = null;

        if (!string.IsNullOrWhiteSpace(type))
            {
            try
                {
                activityType = ParseType(type);
                }
            catch (ArgumentException ex)
                {
                return BadRequest(new
                    {
                    message = ex.Message
                    });
                }
            }

        var activities = await _trainingPlanRepository
            .GetAvailableActivitiesForChildAsync(
                specialistId.Value,
                childId,
                activityType,
                cancellationToken);

        return Ok(activities);
        }


    [HttpPost("specialist/children/{childId:guid}/activities")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> AssignActivityToChild(
        Guid childId,
        [FromBody] AssignActivityToChildRequest request,
        CancellationToken cancellationToken)
        {
        var specialistId = GetCurrentUserId();

        if (specialistId is null)
            return Unauthorized(new
                {
                message = "المستخدم غير مصادق عليه."
                });

        var result = await _trainingPlanRepository
            .AssignActivityToChildAsync(
                specialistId.Value,
                childId,
                request,
                cancellationToken);

        if (result is null)
            return BadRequest(new
                {
                message =
                    "تعذر إضافة النشاط. تأكد أن الطفل تابع لك، وأن النشاط موجود وغير محذوف، وأنه غير مضاف مسبقًا."
                });

        return Ok(new
            {
            message = "تمت إضافة النشاط إلى الخطة التدريبية بنجاح.",
            activity = result
            });
        }


    [HttpDelete("specialist/children/{childId:guid}/activities/{activityId:guid}")]
    [Authorize(Roles = "أخصائي/ة")]
    public async Task<IActionResult> RemoveActivityFromTrainingPlan(
        Guid childId,
        Guid activityId,
        CancellationToken cancellationToken)
        {
        var specialistId = GetCurrentUserId();

        if (specialistId is null)
            return Unauthorized(new
                {
                message = "المستخدم غير مصادق عليه."
                });

        var removed = await _trainingPlanRepository
            .RemoveActivityFromTrainingPlanAsync(
                specialistId.Value,
                childId,
                activityId,
                cancellationToken);

        if (!removed)
            return NotFound(new
                {
                message = "النشاط غير موجود في الخطة التدريبية."
                });

        return Ok(new
            {
            message = "تم حذف النشاط من الخطة التدريبية بنجاح."
            });
        }

    [HttpGet("children/{childId:guid}/activities/summary")]
    [Authorize(Roles = "ولي أمر,أخصائي/ة,معلم/ة")]
    public async Task<IActionResult> GetChildActivitiesSummary(
        Guid childId,
        CancellationToken cancellationToken)
        {
        var result = await _trainingPlanRepository
            .GetChildActivitiesSummaryAsync(
                childId,
                cancellationToken);

        return Ok(result);
        }
    [HttpGet("children/{childId:guid}/activities")]
    [Authorize(Roles = "ولي أمر,أخصائي/ة,معلم/ة")]
    public async Task<IActionResult> GetChildActivities(
        Guid childId,
        [FromQuery] string type,
        CancellationToken cancellationToken)
        {
        ActivityType activityType;

        try
            {
            activityType = ParseType(type);
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }

        var activities = await _trainingPlanRepository
            .GetChildActivitiesAsync(
                childId,
                activityType,
                cancellationToken);

        return Ok(activities);
        }

    [HttpGet("children/{childId:guid}/activities/{activityId:guid}")]
    [Authorize(Roles = "ولي أمر,أخصائي/ة,معلم/ة")]
    public async Task<IActionResult> GetChildActivityById(
        Guid childId,
        Guid activityId,
        CancellationToken cancellationToken)
        {
        var activity = await _trainingPlanRepository
            .GetChildActivityByIdAsync(
                childId,
                activityId,
                cancellationToken);

        if (activity is null)
            return NotFound(new
                {
                message = "النشاط غير موجود في الخطة التدريبية."
                });

        return Ok(activity);
        }

    private Guid? GetCurrentUserId()
        {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userId, out var id))
            return id;

        return null;
        }



    private static ActivityType ParseType(string type)
        {
        return type.Trim().ToLower() switch
            {
                "test" => ActivityType.اختبارات,
                "game" => ActivityType.ألعاب,

                _ => throw new ArgumentException(
                    "نوع النشاط غير صحيح. استخدم test أو game.")
                };
        }
    [HttpPost("children/{childId:guid}/activities/{planActivityId:guid}/submit")]
    [Authorize (Roles ="ولي أمر")]

    public async Task<IActionResult> SubmitActivityAnswers(
        Guid childId,
        Guid planActivityId,
        [FromBody] SubmitActivityAnswersRequest request,
        CancellationToken cancellationToken)
        {
        var success = await _trainingPlanRepository
            .SubmitActivityAnswersAsync(
                childId,
                planActivityId,
                request,
                cancellationToken);

        if (!success)
            return NotFound(new
                {
                message = "Activity not found."
                });

        return Ok(new
            {
            message = "Activity submitted successfully."
            });
        }
    [HttpGet("children/{childId:guid}/activities/{planActivityId:guid}/result")]
    [Authorize(Roles = "=أخصائي/ة,معلم/ة")]


    public async Task<ActionResult<TrainingActivityResultResponse>>
        GetActivityResult(
            Guid childId,
            Guid planActivityId,
            CancellationToken cancellationToken)
        {
        var result = await _trainingPlanRepository
            .GetTrainingActivityResultAsync(
                childId,
                planActivityId,
                cancellationToken);

        if (result is null)
            return NotFound("Activity result not found.");

        return Ok(result);
        }
    }