using Dayline.Api.Dtos;
using Dayline.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dayline.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TimelineController : ControllerBase
{
    private readonly ILogger<TimelineController> _logger;
    private readonly ITimelineService _timelineService;

    public TimelineController(
        ILogger<TimelineController> logger,
        ITimelineService timelineService)
    {
        _logger = logger;
        _timelineService = timelineService;
    }

    // Urine and stool logs together, newest first. Defaults to the last 7 days when from/to are omitted.
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetTimeline([FromQuery] TimelineRequestDto timelineRequestDto)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        _logger.LogInformation("TimelineController - Retrieving timeline for user {UserId}", userId);
        var timeline = await _timelineService.GetTimelineAsync(userId, timelineRequestDto);
        return Ok(timeline);
    }
}
