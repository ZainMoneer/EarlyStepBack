using EarlyStep.BLL.Helper;
using EarlyStep.Contracts.DTOS.Requests.ActivityRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/activities")]
[Authorize(Roles = "Admin")]
public class ActivityMediaController : ControllerBase
    {

    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage(
        [FromForm] UploadImageRequest request,
        CancellationToken cancellationToken)
        {
        if (request.File == null || request.File.Length == 0)
            return BadRequest(new { message = "لم يتم اختيار ملف." });

        var url = await FileSettings.UploadFileAsync(request.File, "options", cancellationToken);

        return Ok(new { url });
        }
    }