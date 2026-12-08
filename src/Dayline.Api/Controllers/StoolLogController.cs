using System.ComponentModel.DataAnnotations;
using Dayline.Api.Dtos;
using Dayline.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dayline.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StoolLogController : ControllerBase
{
    private readonly ILogger<StoolLogController> _logger;
    private readonly IStoolLogService _stoolService;

    public StoolLogController(
        ILogger<StoolLogController> logger,
        IStoolLogService stoolService)
    {
        _logger = logger;
        _stoolService = stoolService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetStoolLogs()
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var stool = await _stoolService.GetStoolLogsByUserIdAsync(userId);
        return Ok(stool);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddStoolLog([FromBody] StoolLogRequestDto stoolLogRequestDto)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        _logger.LogInformation("StoolLogController - Adding new stool log for user {UserId}", userId);
        var newStoolLog = await _stoolService.AddStoolLogAsync(stoolLogRequestDto, userId);
        return CreatedAtAction(nameof(GetStoolLog), new { stoolLogId = newStoolLog.Id }, newStoolLog);
    }

    [HttpGet("{stoolLogId}")]
    [Authorize]
    public async Task<IActionResult> GetStoolLog([FromRoute] Guid stoolLogId)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }
        if (stoolLogId == Guid.Empty)
        {
            throw new ValidationException("StoolLogId is required.");
        }
        _logger.LogInformation("StoolLogController - Retrieving stool log for user {UserId}", userId);
        var stoolLog = await _stoolService.GetStoolLogByIdAsync(stoolLogId, userId);
        return Ok(stoolLog);
    }

    [HttpPut("{stoolLogId}")]
    [Authorize]
    public async Task<IActionResult> UpdateStoolLog([FromRoute] Guid stoolLogId, [FromBody] StoolLogRequestDto stoolLogRequestDto)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }
        if (stoolLogId == Guid.Empty)
        {
            throw new ValidationException("StoolLogId is required.");
        }

        _logger.LogInformation("StoolLogController - Updating stool log for user {UserId} and stool log ID {StoolLogId}", userId, stoolLogId);
        var stoolLog = await _stoolService.UpdateStoolLogAsync(stoolLogRequestDto, userId, stoolLogId);
        return Ok(stoolLog);
    }

}
