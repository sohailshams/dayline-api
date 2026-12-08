using System.ComponentModel.DataAnnotations;
using Dayline.Api.Dtos;
using Dayline.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dayline.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UrineLogController : ControllerBase
{
    private readonly ILogger<UrineLogController> _logger;
    private readonly IUrineLogService _urineService;

    public UrineLogController(
        ILogger<UrineLogController> logger,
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
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var urine = await _urineService.GetUrineLogsByUserIdAsync(userId);
        return Ok(urine);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddUrineLog([FromBody] UrineLogRequestDto urineLogRequestDto)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        _logger.LogInformation("UrineLogController - Adding new urine log for user {UserId}", userId);
        var newUrineLog = await _urineService.AddUrineLogAsync(urineLogRequestDto, userId);
        return CreatedAtAction(nameof(GetUrineLog), new { urineLogId = newUrineLog.Id }, newUrineLog);
    }

    [HttpGet("{urineLogId}")]
    [Authorize]
    public async Task<IActionResult> GetUrineLog([FromRoute] Guid urineLogId)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }
        if (urineLogId == Guid.Empty)
        {
            throw new ValidationException("UrineLogId is required.");
        }
        _logger.LogInformation("UrineLogController - Retrieving urine log for user {UserId}", userId);
        var urineLog = await _urineService.GetUrineLogByIdAsync(urineLogId, userId);
        return Ok(urineLog);
    }

    [HttpPut("{urineLogId}")]
    [Authorize]
    public async Task<IActionResult> UpdateUrineLog([FromRoute] Guid urineLogId, [FromBody] UrineLogRequestDto urineLogRequestDto)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }
        if (urineLogId == Guid.Empty)
        {
            throw new ValidationException("UrineLogId is required.");
        }

        _logger.LogInformation("UrineLogController - Updating urine log for user {UserId} and urine log ID {UrineLogId}", userId, urineLogId);
        var urineLog = await _urineService.UpdateUrineLogAsync(urineLogRequestDto, userId, urineLogId);
        return Ok(urineLog);
    }

}
