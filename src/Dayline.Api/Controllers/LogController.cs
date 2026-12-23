using System.ComponentModel.DataAnnotations;
using Dayline.Api.Dtos;
using Dayline.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dayline.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LogController : ControllerBase
{
    private readonly ILogger<LogController> _logger;
    private readonly IStoolLogService _stoolService;

    public LogController(
        ILogger<LogController> logger,
        IStoolLogService stoolService)
    {
        _logger = logger;
        _stoolService = stoolService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetUrineAndStoolLogs()
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var stool = await _stoolService.GetStoolLogsByUserIdAsync(userId);
        return Ok(stool);
    }
}
