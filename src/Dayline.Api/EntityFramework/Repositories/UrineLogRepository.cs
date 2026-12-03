using Dayline.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Dayline.Api.EntityFramework.Repositories;

public class UrineLogRepository : IUrineLogRepository
{
    private readonly ILogger<UrineLogRepository> _logger;
    private readonly DaylineDbContext _dbContext;

    public UrineLogRepository(
        ILogger<UrineLogRepository> logger,
        DaylineDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public async Task<UrineLog> AddUrineLogAsync(UrineLog urineLog)
    {
        _logger.LogInformation("UrineLogRepository - Adding new urine log for user {UserId}", urineLog.UserId);
        if (string.IsNullOrEmpty(urineLog.UserId))
        {
            _logger.LogWarning("UrineLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(urineLog.UserId));
        }
        _dbContext.UrineLogs.Add(urineLog);
        await _dbContext.SaveChangesAsync();
        return urineLog;
    }

    public async Task<IEnumerable<UrineLog>> GetUrineLogsByUserIdAsync(string userId)
    {
        _logger.LogInformation("UrineLogRepository - Fetching urine logs for user {UserId}", userId);
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("UrineLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }
        var urineLogs = await _dbContext.UrineLogs
            .Where(urineLog => urineLog.UserId == userId)
            .OrderByDescending(x => x.OccurredAt)
            .AsNoTracking()
            .ToListAsync();

        _logger.LogInformation("UrineLogRepository - Fetched {Count} urine logs for user {UserId}", urineLogs.Count, userId);
        return urineLogs;
    }
}
