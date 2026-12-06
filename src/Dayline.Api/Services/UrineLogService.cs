using System.Data.Common;
using Dayline.Api.Dtos;
using Dayline.Api.EntityFramework.Repositories;
using Dayline.Api.Exceptions;
using Dayline.Api.Mappings;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dayline.Api.Services;

public class UrineLogService : IUrineLogService
{
    private readonly ILogger<UrineLogService> _logger;
    private readonly IValidator<UrineLogRequestDto> _validator;
    private readonly IValidator<UrineLogDto> _urineLogDtoValidator;
    private readonly IUrineLogRepository _urineLogRepository;

    public UrineLogService(
        ILogger<UrineLogService> logger,
        IValidator<UrineLogRequestDto> validator,
        IValidator<UrineLogDto> urineLogDtoValidator,
        IUrineLogRepository urineLogRepository)
    {
        _logger = logger;
        _validator = validator;
        _urineLogDtoValidator = urineLogDtoValidator;
        _urineLogRepository = urineLogRepository;
    }


    public async Task<IEnumerable<UrineLogDto>> GetUrineLogsByUserIdAsync(string userId)
    {
        try
        {
            _logger.LogInformation("UrineLogService - Fetching urine logs for user {UserId}", userId);
            if (string.IsNullOrWhiteSpace(userId))
            {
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

    public async Task<UrineLogDto> AddUrineLogAsync(UrineLogRequestDto urineLogRequestDto, string userId)
    {
        try
        {
            _logger.LogInformation("UrineLogService - Adding new urine log for user {UserId}", userId);
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }

            var validationResult = await _validator.ValidateAsync(urineLogRequestDto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                // FluentValidation also have ValidationException but GlobalExceptionHandlerMiddleware handles .Net ValidationException.
                throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed: {errors}");
            }

            var urineLog = urineLogRequestDto.ToModel(userId);
            urineLog.CreatedAt = DateTime.UtcNow;
            urineLog.OccurredAt = urineLogRequestDto.OccurredAt.ToUniversalTime();
            urineLog.UpdatedAt = null;

            var addedUrineLog = await _urineLogRepository.AddUrineLogAsync(urineLog);
            return addedUrineLog.ToDto();
        }
        catch (Exception ex) when (ex is DbUpdateException or DbException)
        {
            throw new DatabaseOperationException("Failed to add urine log.", ex);
        }
    }

    public async Task<UrineLogDto> GetUrineLogByIdAsync(Guid urineLogId, string userId)
    {
        try
        {
            _logger.LogInformation("UrineLogService - Fetching urine log by {UrineLogId} for user {UserId}", urineLogId, userId);
            if (urineLogId == Guid.Empty)
            {
                throw new ValidationException("UrineLogId is required.");
            }
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }
            var urineLog = await _urineLogRepository.GetUrineLogByIdAsync(urineLogId, userId);
            if (urineLog == null)
            {
                throw new NotFoundException($"Urine log with ID {urineLogId} not found for user {userId}.");
            }
            return urineLog.ToDto();
        }
        catch (DbException ex)
        {
            throw new DatabaseOperationException("Failed to fetch urine log.", ex);
        }
    }

    public async Task<UrineLogDto> UpdateUrineLogAsync(UrineLogRequestDto urineLogRequestDto, string userId, Guid urineLogId)
    {
        try
        {
            _logger.LogInformation("UrineLogService - Updating urine log for user {UserId} and urine log ID {UrineLogId}", userId, urineLogId);
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }
            if (urineLogId == Guid.Empty)
            {
                throw new ValidationException("UrineLogId is required.");
            }

            var validationResult = await _validator.ValidateAsync(urineLogRequestDto);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                // FluentValidation also have ValidationException but GlobalExceptionHandlerMiddleware handles .Net ValidationException.
                throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed: {errors}");
            }

            var existingUrineLog = await _urineLogRepository.GetUrineLogByIdAsync(urineLogId, userId);
            if (existingUrineLog == null)
            {
                throw new NotFoundException($"Urine log with ID {urineLogId} not found for user {userId}.");
            }

            existingUrineLog.UpdatedAt = DateTime.UtcNow;
            existingUrineLog.OccurredAt = urineLogRequestDto.OccurredAt.ToUniversalTime();
            existingUrineLog.Color = urineLogRequestDto.Color!.Value;
            existingUrineLog.Difficulty = urineLogRequestDto.Difficulty!.Value;
            existingUrineLog.PainLevel = urineLogRequestDto.PainLevel!.Value;
            existingUrineLog.BloodVisible = urineLogRequestDto.BloodVisible;
            existingUrineLog.Notes = urineLogRequestDto.Notes;

            var updatedUrineLog = await _urineLogRepository.UpdateUrineLogAsync(existingUrineLog);
            return updatedUrineLog.ToDto();
        }
        catch (Exception ex) when (ex is DbUpdateException or DbException)
        {
            throw new DatabaseOperationException("Failed to update urine log.", ex);
        }
    }
}
