using EarlyStep.BLL.Interfaces;
using EarlyStep.BLL.Utility;
using EarlyStep.Contracts.DTOS.Requests.ChildRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChildrenController : ControllerBase
    {
    private readonly IChildRepository _childRepository;

    public ChildrenController(IChildRepository childRepository)
        {
        _childRepository = childRepository;
        }


    private Guid? CurrentUserId()
        {
        var value = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out var id)
            ? id
            : null;
        }

    private BadRequestObjectResult? ValidateChildRequest(
        CreateChildRequest request)
        {
        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest("اسم الطفل مطلوب.");

        if (!request.Gender.HasValue)
            return BadRequest("الجنس مطلوب.");

        var age = AgeCalculator.CalculateAge(
            request.BirthDate);

        if (age < 2 || age > 10)
            return BadRequest(
                "عمر الطفل يجب أن يكون بين 2 و 10 سنوات.");

        return null;
        }



    [HttpPost]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> Create(
        [FromForm] CreateChildRequest request,
        CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        var validationError =
            ValidateChildRequest(request);

        if (validationError is not null)
            return validationError;

        var child = await _childRepository.CreateAsync(
            userId.Value,
            request,
            cancellationToken);

        return Ok(child);
        }

    [HttpPatch("{id:guid}")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromForm] UpdateChildRequest request,
        CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        if (request.BirthDate.HasValue)
            {
            var age = AgeCalculator.CalculateAge(
                request.BirthDate.Value);

            if (age < 2 || age > 10)
                return BadRequest(
                    "عمر الطفل يجب أن يكون بين 2 و 10 سنوات.");
            }

        var child = await _childRepository.UpdateAsync(
            id,
            userId.Value,
            request,
            cancellationToken);

        if (child is null)
            return NotFound();

        return Ok(child);
        }
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        var deleted = await _childRepository.DeleteAsync(
            id,
            userId.Value,
            cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
        }

    [HttpGet("GetMyChildren")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> GetMyChildren(
        CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        var children =
            await _childRepository.GetMyChildrenAsync(
                userId.Value,
                cancellationToken);

        return Ok(children);
        }

    [HttpGet("{childId:guid}")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> GetChild(
        Guid childId,
        CancellationToken cancellationToken)
        {
        var parentId = CurrentUserId();

        if (parentId is null)
            return Unauthorized();

        var child = await _childRepository.GetByIdAsync(
            childId,
            parentId.Value,
            cancellationToken);

        if (child is null)
            return NotFound();

        return Ok(child);
        }


    [HttpGet("{id:guid}/games")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> GetAssignedGames(
        Guid id,
        CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        // التحقق أن الطفل تابع لولي الأمر
        var child = await _childRepository.GetByIdAsync(
            id,
            userId.Value,
            cancellationToken);

        if (child is null)
            return NotFound();

        var games = await _childRepository.GetAssignedGamesAsync(
            id,
            cancellationToken);

        return Ok(games);
        }
    [HttpGet("{id:guid}/tests")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> GetAssignedTests(
    Guid id,
    CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        // التحقق أن الطفل تابع لولي الأمر
        var child = await _childRepository.GetByIdAsync(
            id,
            userId.Value,
            cancellationToken);

        if (child is null)
            return NotFound();

        var tests = await _childRepository.GetAssignedTestsAsync(
            id,
            cancellationToken);

        return Ok(tests);
        }

    [HttpGet("{id:guid}/reports")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> GetReports(
    Guid id,
    CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();


        var reports = await _childRepository.GetReportsAsync(
            id,
            cancellationToken);

        return Ok(reports);
        }
    [HttpGet("{childId:guid}/reports/{reportId:guid}")]
    [Authorize(Roles = "ولي أمر")]
    public async Task<IActionResult> GetReportDetails(
     Guid childId,
     Guid reportId,
     CancellationToken cancellationToken)
        {
        var userId = CurrentUserId();

        if (userId is null)
            return Unauthorized();

        var report = await _childRepository.GetReportDetailsAsync(
            childId,
            reportId,
            cancellationToken);

        if (report is null)
            return NotFound("التقرير غير موجود.");

        return Ok(report);
        }
    }