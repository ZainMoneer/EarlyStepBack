using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.AdminRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,SuperAdmin")]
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

    [HttpGet("games")]
    public async Task<IActionResult> GetGames(
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .GetGamesAsync(
                categoryId,
                cancellationToken);

        return Ok(result);
        }


    [HttpGet("games/{id:guid}")]
    public async Task<IActionResult> GetGameById(
        Guid id,
        CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .GetGameByIdAsync(
                id,
                cancellationToken);

        if (result == null)
            {
            return NotFound(new
                {
                message = "اللعبة غير موجودة."
                });
            }

        return Ok(result);
        }
    [HttpGet("games/categories")]
    public async Task<IActionResult> GetGameCategories(
    CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .GetGameCategoriesAsync(cancellationToken);

        return Ok(result);
        }


    [HttpPost("games")]
    public async Task<IActionResult> CreateGame(
        [FromBody] ActivityRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var adminId = GetCurrentUserId();

            var result = await _activityRepository
                .CreateGameAsync(
                    request,
                    adminId,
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
        catch (UnauthorizedAccessException ex)
            {
            return Forbid();
            }
        catch (Exception ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        }


    [HttpPut("games/{id:guid}")]
    public async Task<IActionResult> UpdateGame(
        Guid id,
        [FromBody] ActivityRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var result = await _activityRepository
                .UpdateGameAsync(
                    id,
                    request,
                    cancellationToken);

            if (result == null)
                {
                return NotFound(new
                    {
                    message = "اللعبة غير موجودة."
                    });
                }

            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new
                {
                message = ex.Message
                });
            }
        catch (Exception ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        }


    [HttpDelete("games/{id:guid}")]
    public async Task<IActionResult> DeleteGame(
        Guid id,
        CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .DeleteGameAsync(
                id,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message = "اللعبة غير موجودة."
                });
            }

        return Ok(new
            {
            message = "تم حذف اللعبة بنجاح."
            });
        }

    [HttpGet("tests")]
    public async Task<IActionResult> GetTests(
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .GetTestsAsync(
                categoryId,
                cancellationToken);

        return Ok(result);
        }


    [HttpGet("tests/{id:guid}")]
    public async Task<IActionResult> GetTestById(
        Guid id,
        CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .GetTestByIdAsync(
                id,
                cancellationToken);

        if (result == null)
            {
            return NotFound(new
                {
                message = "الاختبار غير موجود."
                });
            }

        return Ok(result);
        }
    [HttpGet("tests/categories")]
    public async Task<IActionResult> GetTestCategories(
    CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .GetTestCategoriesAsync(cancellationToken);

        return Ok(result);
        }


    [HttpPost("tests")]
    public async Task<IActionResult> CreateTest(
        [FromBody] CreateTestRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var adminId = GetCurrentUserId();

            var result = await _activityRepository
                .CreateTestAsync(
                    request,
                    adminId,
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
        catch (UnauthorizedAccessException)
            {
            return Forbid();
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        catch (Exception ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        }


    [HttpPut("tests/{id:guid}")]
    public async Task<IActionResult> UpdateTest(
        Guid id,
        [FromBody] CreateTestRequest request,
        CancellationToken cancellationToken)
        {
        try
            {
            var result = await _activityRepository
                .UpdateTestAsync(
                    id,
                    request,
                    cancellationToken);

            if (result == null)
                {
                return NotFound(new
                    {
                    message = "الاختبار غير موجود."
                    });
                }

            return Ok(result);
            }
        catch (KeyNotFoundException ex)
            {
            return NotFound(new
                {
                message = ex.Message
                });
            }
        catch (ArgumentException ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        catch (Exception ex)
            {
            return BadRequest(new
                {
                message = ex.Message
                });
            }
        }


    [HttpDelete("tests/{id:guid}")]
    public async Task<IActionResult> DeleteTest(
        Guid id,
        CancellationToken cancellationToken)
        {
        var result = await _activityRepository
            .DeleteTestAsync(
                id,
                cancellationToken);

        if (!result)
            {
            return NotFound(new
                {
                message = "الاختبار غير موجود."
                });
            }

        return Ok(new
            {
            message = "تم حذف الاختبار بنجاح."
            });
        }


    private Guid GetCurrentUserId()
        {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            {
            throw new UnauthorizedAccessException(
                "المستخدم غير مسجل الدخول.");
            }

        return Guid.Parse(userId);
        }
    }