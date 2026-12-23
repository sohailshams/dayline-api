using System.Data.Common;
using Dayline.Api.Dtos;
using Dayline.Api.EntityFramework.Repositories;
using Dayline.Api.Exceptions;
using Dayline.Api.Mappings;
using FluentValidation;

namespace Dayline.Api.Services;

public class TimelineService : ITimelineService
{
    private const int DefaultRangeDays = 30;

    private readonly ILogger<TimelineService> _logger;
    private readonly IValidator<TimelineRequestDto> _validator;
    private readonly IStoolLogRepository _stoolLogRepository;
    private readonly IUrineLogRepository _urineLogRepository;

    public TimelineService(
        ILogger<TimelineService> logger,
        IValidator<TimelineRequestDto> validator,
        IStoolLogRepository stoolLogRepository,
        IUrineLogRepository urineLogRepository)
    {
        _logger = logger;
        _validator = validator;
        _stoolLogRepository = stoolLogRepository;
        _urineLogRepository = urineLogRepository;
    }

    public async Task<IEnumerable<TimelineLogDto>> GetTimelineAsync(string userId, TimelineRequestDto timelineRequestDto)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
        }

        var validationResult = await _validator.ValidateAsync(timelineRequestDto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            // FluentValidation also have ValidationException but GlobalExceptionHandlerMiddleware handles .Net ValidationException.
            throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed: {errors}");
        }

        var to = timelineRequestDto.To?.ToUniversalTime() ?? DateTime.UtcNow;
        var from = timelineRequestDto.From?.ToUniversalTime() ?? to.AddDays(-DefaultRangeDays);
        _logger.LogInformation("TimelineService - Fetching timeline for user {UserId} from {From} to {To}", userId, from, to);

        try
        {
            // One after the other: a single DbContext can not run two queries at the same time.
            var stoolLogs = await _stoolLogRepository.GetStoolLogsByDateRangeAsync(userId, from, to);
            var urineLogs = await _urineLogRepository.GetUrineLogsByDateRangeAsync(userId, from, to);

            return stoolLogs.Select(stoolLog => stoolLog.ToTimelineStoolLog())
                .Concat(urineLogs.Select(urineLog => urineLog.ToTimelineUrineLog()))
                .OrderByDescending(entry => entry.OccurredAt)
                .ToList();
        }
        catch (DbException ex)
        {
            throw new DatabaseOperationException("Failed to fetch timeline.", ex);
        }
    }
}
