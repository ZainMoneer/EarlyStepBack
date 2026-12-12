using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/initial-assessment")]
public class InitialAssessmentController : ControllerBase
    {
    private readonly IInitialAssessmentRepository _repository;

    public InitialAssessmentController(
        IInitialAssessmentRepository repository)
        {
        _repository = repository;
        }



    [HttpGet("categories")]
    [Authorize]
    public async Task<IActionResult> GetCategories(
    CancellationToken cancellationToken)
        {
        var result =
            await _repository.GetInitialAssessmentCategoriesAsync(
                cancellationToken);

        return Ok(result);
        }



    [HttpPost("categories/{categoryId:guid}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> AddCategory(
        Guid categoryId,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.AddCategoryToInitialAssessmentAsync(
                categoryId,
                cancellationToken);

        if (!result)
            {
            return BadRequest(new
                {
                message =
                    "التصنيف غير موجود أو مضاف مسبقاً إلى التقييم الأولي."
                });
            }

        return Ok(new
            {
            message =
                "تمت إضافة التصنيف إلى التقييم الأولي بنجاح."
            });
        }

    [HttpDelete("categories/{categoryId:guid}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> RemoveCategory(
        Guid categoryId,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.RemoveCategoryFromInitialAssessmentAsync(
                categoryId,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message =
                    "التصنيف غير موجود أو غير مضاف إلى التقييم الأولي."
                });
            }

        return Ok(new
            {
            message =
                "تم حذف التصنيف من التقييم الأولي."
            });
        }


    [HttpPost("questions")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> AddQuestions(
        [FromBody] AddInitialAssessmentQuestionsRequest request,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.AddQuestionsToInitialAssessmentAsync(
                request,
                cancellationToken);

        if (!result)
            {
            return BadRequest(new
                {
                message =
                    "الأسئلة غير موجودة أو أحد التصنيفات غير مضاف إلى التقييم الأولي."
                });
            }

        return Ok(new
            {
            message =
                "تمت إضافة الأسئلة إلى التقييم الأولي بنجاح."
            });
        }


    [HttpDelete("questions/{questionId:guid}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> RemoveQuestion(
        Guid questionId,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.RemoveQuestionFromInitialAssessmentAsync(
                questionId,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message =
                    "السؤال غير موجود ضمن أسئلة التقييم الأولي."
                });
            }

        return Ok(new
            {
            message =
                "تم حذف السؤال من التقييم الأولي."
            });
        }


    // ==========================================
    // Games: ألعاب جاهزة داخل التقييم الأولي
    // ==========================================

    [HttpGet("games")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> GetGames(
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.GetInitialAssessmentGamesAsync(
                cancellationToken);

        return Ok(result);
        }

    [HttpPost("games")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> AddGames(
        [FromBody] AddInitialAssessmentGamesRequest request,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.AddGamesToInitialAssessmentAsync(
                request,
                cancellationToken);

        if (!result)
            {
            return BadRequest(new
                {
                message =
                    "اسم اللعبة غير صالح أو التصنيف غير مضاف إلى التقييم الأولي."
                });
            }

        return Ok(new
            {
            message =
                "تمت إضافة الألعاب إلى التقييم الأولي بنجاح."
            });
        }

    [HttpDelete("games/{categoryId:guid}/{gameSlug}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> RemoveGame(
        Guid categoryId,
        string gameSlug,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.RemoveGameFromInitialAssessmentAsync(
                categoryId,
                gameSlug,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message =
                    "اللعبة غير موجودة ضمن ألعاب التقييم الأولي."
                });
            }

        return Ok(new
            {
            message =
                "تم حذف اللعبة من التقييم الأولي."
            });
        }

    [HttpPost("{assessmentId:guid}/games/{gameSlug}/result")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> SubmitGameResult(
        Guid assessmentId,
        string gameSlug,
        [FromBody] SubmitInitialAssessmentGameResultRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var result =
                await _repository.SubmitInitialAssessmentGameResultAsync(
                    assessmentId,
                    gameSlug,
                    request,
                    cancellationToken);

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
            return BadRequest(new { message = ex.Message });
            }
        }


    [HttpPost("{childId:guid}/start")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> StartInitialAssessment(
        Guid childId,
        CancellationToken cancellationToken)
        {
        var result =
            await _repository.StartInitialAssessmentAsync(
                childId,
                cancellationToken);

        if (result == null)
            {
            // الطفل أخذ التقييم من قبل (الواجهة تعرض «أكمل التقييم» لهذه الرسالة)
            if (await _repository.HasInitialAssessmentAsync(
                    childId,
                    cancellationToken))
                {
                return NotFound(new
                    {
                    message = "لا يوجد تقييم أولي متاح حالياً."
                    });
                }

            // ما في أسئلة ولا ألعاب مختارة في تصنيفات التقييم
            return NotFound(new
                {
                message =
                    "التقييم الأولي غير جاهز بعد: لم تُختر أسئلة أو ألعاب لتصنيفاته. يرجى المحاولة لاحقاً."
                });
            }

        Console.WriteLine($"AssessmentId: {result.AssessmentId}");

        return Ok(result);
        }


    [HttpPost("{assessmentId}/answer")]
    [Authorize(Roles = "ولي أمر")]

    public async Task<IActionResult> SubmitAnswer(
        Guid assessmentId,
        SubmitInitialAssessmentAnswerRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var result =
                await _repository.SubmitInitialAssessmentAnswerAsync(
                    assessmentId,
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
        catch (InvalidOperationException ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        }

    [HttpPost("{assessmentId:guid}/complete")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> CompleteAssessment(
    Guid assessmentId,
    CancellationToken cancellationToken)
        {
        var result =
            await _repository.CompleteInitialAssessmentAsync(
                assessmentId,
                cancellationToken);

        if (result == null)
            {
            return BadRequest(new
                {
                message =
                    "لا يمكن إنهاء التقييم. تأكد من الإجابة على جميع الأسئلة."
                });
            }

        return Ok(result);
        }

[HttpGet("{childId:guid}/result")]
[Authorize(Roles = "Admin,أخصائي/ة")]
public async Task<IActionResult> GetResult(
    Guid childId,
    CancellationToken cancellationToken)
    {
    var userIdValue = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (!Guid.TryParse(userIdValue, out var currentUserId))
        return Unauthorized();

    var currentUserRole = User.IsInRole("Admin")
        ? "Admin"
        : "أخصائي/ة";

    try
        {
        var result = await _repository
            .GetInitialAssessmentResultAsync(
                childId,
                currentUserId,
                currentUserRole,
                cancellationToken);

        if (result is null)
            return NotFound(
                "No completed assessment found for this child.");

        return Ok(result);
        }
    catch (UnauthorizedAccessException)
        {
        return Forbid();
        }
    }
    }