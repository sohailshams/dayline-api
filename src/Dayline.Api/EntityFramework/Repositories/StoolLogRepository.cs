using Dayline.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Dayline.Api.EntityFramework.Repositories;

public class StoolLogRepository : IStoolLogRepository
{
    private readonly ILogger<StoolLogRepository> _logger;
    private readonly DaylineDbContext _dbContext;

    public StoolLogRepository(
        ILogger<StoolLogRepository> logger,
        DaylineDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public async Task<StoolLog> AddStoolLogAsync(StoolLog stoolLog)
    {
        _logger.LogInformation("StoolLogRepository - Adding new stool log for user {UserId}", stoolLog.UserId);
        if (string.IsNullOrWhiteSpace(stoolLog.UserId))
        {
            _logger.LogWarning("StoolLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(stoolLog.UserId));
        }
        _dbContext.StoolLogs.Add(stoolLog);
        await _dbContext.SaveChangesAsync();
        return stoolLog;
    }

    public async Task<StoolLog?> GetStoolLogByIdAsync(Guid stoolLogId, string userId)
    {
        _logger.LogInformation("StoolLogRepository - Fetching stool log with ID {StoolLogId} for user {UserId}", stoolLogId, userId);
        if (stoolLogId == Guid.Empty)
        {
            _logger.LogWarning("StoolLogRepository - StoolLogId is null or empty");
            throw new ArgumentException("StoolLogId cannot be null or empty", nameof(stoolLogId));
        }
        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("StoolLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }
        return await _dbContext.StoolLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(stoolLog => stoolLog.Id == stoolLogId && stoolLog.UserId == userId);
    }

    public async Task<IEnumerable<StoolLog>> GetStoolLogsByDateRangeAsync(string userId, DateTime form, DateTime to)
    {
        _logger.LogInformation("StoolLogRepository - Fetching stool logs for user {UserId} from {StartDate} to {EndDate}", userId, form, to);
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }

        if (form == DateTime.MinValue || to == DateTime.MinValue)
        {
            throw new ArgumentException("Start date and end date cannot be null or default values", nameof(form));
        }

        if (form > to)
        {
            throw new ArgumentException("Start date cannot be later than end date", nameof(form));
        }

        return await _dbContext.StoolLogs
            .Where(stoolLog => stoolLog.UserId == userId && stoolLog.OccurredAt >= form && stoolLog.OccurredAt <= to)
            .OrderByDescending(x => x.OccurredAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<StoolLog>> GetStoolLogsByUserIdAsync(string userId)
    {
        _logger.LogInformation("StoolLogRepository - Fetching stool logs for user {UserId}", userId);
        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("StoolLogRepository - UserId is null or empty");
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }
        var stoolLogs = await _dbContext.StoolLogs
            .Where(stoolLog => stoolLog.UserId == userId)
            .OrderByDescending(x => x.OccurredAt)
            .AsNoTracking()
            .ToListAsync();

        _logger.LogInformation("StoolLogRepository - Fetched {Count} stool logs for user {UserId}", stoolLogs.Count, userId);
        return stoolLogs;
    }

    public async Task<StoolLog> UpdateStoolLogAsync(StoolLog stoolLog)
    {
        _logger.LogInformation("StoolLogRepository - Updating stool log with ID {StoolLogId} for user {UserId}", stoolLog.Id, stoolLog.UserId);
        if (stoolLog.Id == Guid.Empty)
        {
            _logger.LogWarning("StoolLogRepository - StoolLogId is null or empty");
            throw new ArgumentException("StoolLogId cannot be null or empty", nameof(stoolLog.Id));
        }
        _dbContext.StoolLogs.Update(stoolLog);
        await _dbContext.SaveChangesAsync();
        return stoolLog;
    }
}
