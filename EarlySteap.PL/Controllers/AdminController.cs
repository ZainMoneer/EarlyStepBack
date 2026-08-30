using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.AdminRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]

public class AdminController : ControllerBase
    {
    private readonly IAdminRepository _adminRepository;
    private readonly IActivityRepository _activityRepository;

    public AdminController(IAdminRepository adminRepository, IActivityRepository activityRepository)
        {
        _adminRepository = adminRepository;
        _activityRepository = activityRepository;

        }
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        CancellationToken cancellationToken)
        {
        var result = await _adminRepository
            .GetDashboardAsync(cancellationToken);

        return Ok(result);
        }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] UserFilterRequest request,
        CancellationToken cancellationToken)
        {
        var result = await _adminRepository
            .GetUsersAsync(
                request,
                cancellationToken);

        return Ok(result);
        }

    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetUserById(
        Guid userId,
        CancellationToken cancellationToken)
        {
        var result = await _adminRepository
            .GetUserByIdAsync(
                userId,
                cancellationToken);

        if (result == null)
            {
            return NotFound(new
                {
                message = "المستخدم غير موجود."
                });
            }

        return Ok(result);
        }


    [HttpPost("assign-children-to-specialist")]
    public async Task<IActionResult> AssignChildrenToSpecialist(
        [FromBody] AssignChildrenToSpecialistRequest request,
        CancellationToken cancellationToken)
        {
        var result = await _adminRepository
            .AssignChildrenToSpecialistAsync(
                request,
                cancellationToken);

        if (!result)
            {
            return BadRequest(new
                {
                message = "تعذر اضافة الأطفال إلى أخصائي."
                });
            }

        return Ok(new
            {
            message = "تمت اضافة الطفل/ الاطفال للاخصائي بنجاح."
            });
        }

    }