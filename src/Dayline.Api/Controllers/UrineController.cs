using Dayline.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dayline.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UrineController : ControllerBase
{
    private readonly ILogger<UrineController> _logger;
    private readonly IUrineLogService _urineService;

    public UrineController(
        ILogger<UrineController> logger,
        IUrineLogService urineService)
    {
        _logger = logger;
        _urineService = urineService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetUrineLogs()
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("UrineController - UserId is null or empty");
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var urine = await _urineService.GetUrineLogsByUserIdAsync(userId);
        return Ok(urine);
    }
}
