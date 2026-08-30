

using Microsoft.AspNetCore.Http;

namespace EarlyStep.Contracts.DTOS.Requests.ActivityRequests;

public class UploadImageRequest
    {
    public IFormFile File { get; set; }
    }