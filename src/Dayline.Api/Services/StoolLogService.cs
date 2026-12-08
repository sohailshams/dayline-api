using System.Data.Common;
using Dayline.Api.Dtos;
using Dayline.Api.EntityFramework.Repositories;
using Dayline.Api.Exceptions;
using Dayline.Api.Mappings;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dayline.Api.Services;

public class StoolLogService : IStoolLogService
{
    private readonly ILogger<StoolLogService> _logger;
    private readonly IValidator<StoolLogRequestDto> _stoolLogRequestDtoValidator;
    private readonly IStoolLogRepository _stoolLogRepository;

    public StoolLogService(
        ILogger<StoolLogService> logger,
        IValidator<StoolLogRequestDto> stoolLogRequestDtoValidator,
        IStoolLogRepository stoolLogRepository)
    {
        _logger = logger;
        _stoolLogRequestDtoValidator = stoolLogRequestDtoValidator;
        _stoolLogRepository = stoolLogRepository;
    }


    public async Task<IEnumerable<StoolLogDto>> GetStoolLogsByUserIdAsync(string userId)
    {
        try
        {
            _logger.LogInformation("StoolLogService - Fetching stool logs for user {UserId}", userId);
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }
            var stoolLogs = await _stoolLogRepository.GetStoolLogsByUserIdAsync(userId);
            var stoolLogDtos = stoolLogs.Select(stoolLog => stoolLog.ToDto()).ToList();
            return stoolLogDtos;
        }
        catch (DbException ex)
        {
            throw new DatabaseOperationException("Failed to fetch stool logs.", ex);
        }
    }

    public async Task<StoolLogDto> AddStoolLogAsync(StoolLogRequestDto stoolLogRequestDto, string userId)
    {
        try
        {
            _logger.LogInformation("StoolLogService - Adding new stool log for user {UserId}", userId);
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }

            var validationResult = await _stoolLogRequestDtoValidator.ValidateAsync(stoolLogRequestDto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                // FluentValidation also have ValidationException but GlobalExceptionHandlerMiddleware handles .Net ValidationException.
                throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed: {errors}");
            }

            var stoolLog = stoolLogRequestDto.ToModel(userId);
            stoolLog.CreatedAt = DateTime.UtcNow;
            stoolLog.OccurredAt = stoolLogRequestDto.OccurredAt.ToUniversalTime();
            stoolLog.UpdatedAt = null;

            var addedStoolLog = await _stoolLogRepository.AddStoolLogAsync(stoolLog);
            return addedStoolLog.ToDto();
        }
        catch (Exception ex) when (ex is DbUpdateException or DbException)
        {
            throw new DatabaseOperationException("Failed to add stool log.", ex);
        }
    }

    public async Task<StoolLogDto> GetStoolLogByIdAsync(Guid stoolLogId, string userId)
    {
        try
        {
            _logger.LogInformation("StoolLogService - Fetching stool log by {StoolLogId} for user {UserId}", stoolLogId, userId);
            if (stoolLogId == Guid.Empty)
            {
                throw new System.ComponentModel.DataAnnotations.ValidationException("StoolLogId is required.");
            }
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }
            var stoolLog = await _stoolLogRepository.GetStoolLogByIdAsync(stoolLogId, userId);
            if (stoolLog == null)
            {
                throw new NotFoundException($"Stool log with ID {stoolLogId} not found for user {userId}.");
            }
            return stoolLog.ToDto();
        }
        catch (DbException ex)
        {
            throw new DatabaseOperationException("Failed to fetch stool log.", ex);
        }
    }

    public async Task<StoolLogDto> UpdateStoolLogAsync(StoolLogRequestDto stoolLogRequestDto, string userId, Guid stoolLogId)
    {
        try
        {
            _logger.LogInformation("StoolLogService - Updating stool log for user {UserId} and stool log ID {StoolLogId}", userId, stoolLogId);
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }
            if (stoolLogId == Guid.Empty)
            {
                throw new System.ComponentModel.DataAnnotations.ValidationException("StoolLogId is required.");
            }

            var validationResult = await _stoolLogRequestDtoValidator.ValidateAsync(stoolLogRequestDto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                // FluentValidation also have ValidationException but GlobalExceptionHandlerMiddleware handles .Net ValidationException.
                throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed: {errors}");
            }

            var existingStoolLog = await _stoolLogRepository.GetStoolLogByIdAsync(stoolLogId, userId);
            if (existingStoolLog == null)
            {
                throw new NotFoundException($"Stool log with ID {stoolLogId} not found for user {userId}.");
            }

            existingStoolLog.UpdatedAt = DateTime.UtcNow;
            existingStoolLog.OccurredAt = stoolLogRequestDto.OccurredAt.ToUniversalTime();
            existingStoolLog.Difficulty = stoolLogRequestDto.Difficulty!.Value;
            existingStoolLog.PainLevel = stoolLogRequestDto.PainLevel!.Value;
            existingStoolLog.BloodVisible = stoolLogRequestDto.BloodVisible;
            existingStoolLog.Notes = stoolLogRequestDto.Notes;
            existingStoolLog.BristolStoolChartType = stoolLogRequestDto.BristolStoolChartType!.Value;

            var updatedStoolLog = await _stoolLogRepository.UpdateStoolLogAsync(existingStoolLog);
            return updatedStoolLog.ToDto();
        }
        catch (Exception ex) when (ex is DbUpdateException or DbException)
        {
            throw new DatabaseOperationException("Failed to update stool log.", ex);
        }
    }
}
