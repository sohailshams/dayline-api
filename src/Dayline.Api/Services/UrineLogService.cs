using System.Data.Common;
using Dayline.Api.Dtos;
using Dayline.Api.EntityFramework.Repositories;
using Dayline.Api.Exceptions;
using Dayline.Api.Mappings;

namespace Dayline.Api.Services;

public class UrineLogService : IUrineLogService
{
    private readonly ILogger<UrineLogService> _logger;
    private readonly IUrineLogRepository _urineLogRepository;

    public UrineLogService(
        ILogger<UrineLogService> logger,
        IUrineLogRepository urineLogRepository)
    {
        _logger = logger;
        _urineLogRepository = urineLogRepository;
    }
    public async Task<IEnumerable<UrineLogDto>> GetUrineLogsByUserIdAsync(string userId)
    {
        try
        {
            _logger.LogInformation("UrineLogService - Fetching urine logs for user {UserId}", userId);
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("UrineLogService - UserId is null or empty");
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }
            var urineLogs = await _urineLogRepository.GetUrineLogsByUserIdAsync(userId);
            var urineLogDtos = urineLogs.Select(urineLog => urineLog.ToDto()).ToList();
            return urineLogDtos;
        }
        catch (DbException ex)
        {
            throw new DatabaseOperationException("Failed to fetch urine logs.", ex);
        }
    }
}
