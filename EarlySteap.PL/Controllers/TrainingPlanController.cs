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

        try
            {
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
        catch (InvalidOperationException ex)
            when (ex.Message == "يجب تعيين معلم للطفل قبل إنشاء الخطة التدريبية.")
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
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
    // إنهاء لعبة من الخطة: بتنحسب مرة وحدة وما بتنعاد
    [HttpPost("children/{childId:guid}/activities/{planActivityId:guid}/complete-game")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> CompleteGame(
        Guid childId,
        Guid planActivityId,
        [FromBody] CompleteGameRequest? request,
        CancellationToken cancellationToken)
        {
        var parentId = GetCurrentUserId();

        if (parentId is null)
            return Unauthorized(new { message = "المستخدم غير مصادق عليه." });

        try
            {
            var success = await _trainingPlanRepository.CompleteGameAsync(
                parentId.Value,
                childId,
                planActivityId,
                request ?? new CompleteGameRequest(),
                cancellationToken);

            if (!success)
                return NotFound(new { message = "اللعبة غير موجودة في الخطة التدريبية." });

            return Ok(new { message = "تم حفظ نتيجة اللعبة." });
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new { message = ex.Message });
            }
        catch (InvalidOperationException ex)
            when (ex.Message == "تم إرسال نتيجة هذا النشاط مسبقًا.")
            {
            return Conflict(new { message = ex.Message });
            }
        }

    [HttpPost("children/{childId:guid}/activities/{planActivityId:guid}/submit")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> SubmitActivityAnswers(
        Guid childId,
        Guid planActivityId,
        [FromBody] SubmitActivityAnswersRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            if (request?.Answers is null ||
                request.Answers.Count == 0)
                {
                return BadRequest(new
                    {
                    message = "يجب إرسال إجابة واحدة على الأقل."
                    });
                }

            var success = await _trainingPlanRepository
                .SubmitActivityAnswersAsync(
                    childId,
                    planActivityId,
                    request,
                    cancellationToken);

            if (!success)
                {
                return NotFound(new
                    {
                    message = "النشاط غير موجود في الخطة التدريبية."
                    });
                }

            return Ok(new
                {
                message = "تم إرسال إجابات النشاط بنجاح."
                });
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        catch (InvalidOperationException ex)
            when (ex.Message == "تم إرسال نتيجة هذا النشاط مسبقًا.")
            {
            return Conflict(new
                {
                message = ex.Message
                });
            }
        }
    [HttpGet("children/{childId:guid}/activities/{planActivityId:guid}/result")]
    [Authorize(Roles = "أخصائي/ة,معلم/ة")]
    public async Task<ActionResult<TrainingActivityResultResponse>>
    GetActivityResult(
        Guid childId,
        Guid planActivityId,
        CancellationToken cancellationToken)
        {
        var currentUserId = GetCurrentUserId();

        if (currentUserId is null)
            return Unauthorized();

        var currentUserRole = User.IsInRole("أخصائي/ة")
            ? "أخصائي/ة"
            : User.IsInRole("معلم/ة")
                ? "معلم/ة"
                : string.Empty;

        try
            {
            var result = await _trainingPlanRepository
                .GetTrainingActivityResultAsync(
                    childId,
                    planActivityId,
                    currentUserId.Value,
                    currentUserRole,
                    cancellationToken);

            if (result is null)
                {
                return NotFound(new
                    {
                    message = "Activity result not found."
                    });
                }

            return Ok(result);
            }
        catch (UnauthorizedAccessException)
            {
            return StatusCode(403, new
                {
                message = "ليس لديك صلاحية لعرض نتيجة نشاط هذا الطفل."
                });
            }
        }
    }