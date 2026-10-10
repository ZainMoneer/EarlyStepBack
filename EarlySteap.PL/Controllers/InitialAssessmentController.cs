using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.InitialAssessmentRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    [Authorize(Roles = "معلم/ة,أخصائي/ة")]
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
            return NotFound(new
                {
                message = "لا يوجد تقييم أولي متاح حالياً."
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
        var result = await _repository
            .GetInitialAssessmentResultAsync(
                childId,
                cancellationToken);

        if (result == null)
            return NotFound(
                "No completed assessment found for this child.");

        return Ok(result);
        }
    }