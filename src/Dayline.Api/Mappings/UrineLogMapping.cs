using Dayline.Api.Models;
using Dayline.Api.Dtos;

namespace Dayline.Api.Mappings;

public static class UrineLogMapping
{
    public static UrineLogDto ToDto(this UrineLog urineLog) => new()
    {
        UserId = urineLog.UserId,
        Color = urineLog.Color,
        BloodVisible = urineLog.BloodVisible,
        Difficulty = urineLog.Difficulty,
        CreatedAt = urineLog.CreatedAt,
        Id = urineLog.Id,
        OccurredAt = urineLog.OccurredAt,
        PainLevel = urineLog.PainLevel,
        Notes = urineLog.Notes,
        UpdatedAt = urineLog.UpdatedAt,
    };

    // userId come from the logged-in user
    public static UrineLog ToModel(this UrineLogRequestDto dto, string userId) => new()
    {
        UserId = userId,
        Color = dto.Color!.Value,
        BloodVisible = dto.BloodVisible,
        Difficulty = dto.Difficulty!.Value,
        OccurredAt = dto.OccurredAt,
        PainLevel = dto.PainLevel!.Value,
        Notes = dto.Notes,
    };
}
