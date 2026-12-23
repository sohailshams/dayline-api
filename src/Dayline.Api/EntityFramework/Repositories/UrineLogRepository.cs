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
        if (string.IsNullOrWhiteSpace(urineLog.UserId))
        {
            _logger.LogWarning("UrineLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(urineLog.UserId));
        }
        _dbContext.UrineLogs.Add(urineLog);
        await _dbContext.SaveChangesAsync();
        return urineLog;
    }

    public async Task<UrineLog?> GetUrineLogByIdAsync(Guid urineLogId, string userId)
    {
        _logger.LogInformation("UrineLogRepository - Fetching urine log with ID {UrineLogId} for user {UserId}", urineLogId, userId);
        if (urineLogId == Guid.Empty)
        {
            _logger.LogWarning("UrineLogRepository - UrineLogId is null or empty");
            throw new ArgumentException("UrineLogId cannot be null or empty", nameof(urineLogId));
        }
        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("UrineLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }
        return await _dbContext.UrineLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(urineLog => urineLog.Id == urineLogId && urineLog.UserId == userId);
    }

    public async Task<IEnumerable<UrineLog>> GetUrineLogsByDateRangeAsync(string userId, DateTime from, DateTime to)
    {
        _logger.LogInformation("UrineLogRepository - Fetching urine logs for user {UserId} from {StartDate} to {EndDate}", userId, from, to);
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }

        if (from == DateTime.MinValue || to == DateTime.MinValue)
        {
            throw new ArgumentException("Start date and end date cannot be null or default values", nameof(from));
        }

        if (from > to)
        {
            throw new ArgumentException("Start date cannot be later than end date", nameof(from));
        }

        return await _dbContext.UrineLogs
            .Where(urineLog => urineLog.UserId == userId && urineLog.OccurredAt >= from && urineLog.OccurredAt <= to)
            .OrderByDescending(x => x.OccurredAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<UrineLog>> GetUrineLogsByUserIdAsync(string userId)
    {
        _logger.LogInformation("UrineLogRepository - Fetching urine logs for user {UserId}", userId);
        if (string.IsNullOrWhiteSpace(userId))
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

    public async Task<UrineLog> UpdateUrineLogAsync(UrineLog urineLog)
    {
        _logger.LogInformation("UrineLogRepository - Updating urine log with ID {UrineLogId} for user {UserId}", urineLog.Id, urineLog.UserId);
        if (urineLog.Id == Guid.Empty)
        {
            _logger.LogWarning("UrineLogRepository - UrineLogId is null or empty");
            throw new ArgumentException("UrineLogId cannot be null or empty", nameof(urineLog.Id));
        }
        _dbContext.UrineLogs.Update(urineLog);
        await _dbContext.SaveChangesAsync();
        return urineLog;
    }
}
