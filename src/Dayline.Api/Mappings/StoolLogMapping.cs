using Dayline.Api.Models;
using Dayline.Api.Dtos;

namespace Dayline.Api.Mappings;

public static class StoolLogMapping
{
    public static StoolLogDto ToDto(this StoolLog stoolLog) => new()
    {
        UserId = stoolLog.UserId,
        BloodVisible = stoolLog.BloodVisible,
        Difficulty = stoolLog.Difficulty,
        CreatedAt = stoolLog.CreatedAt,
        Id = stoolLog.Id,
        OccurredAt = stoolLog.OccurredAt,
        PainLevel = stoolLog.PainLevel,
        Notes = stoolLog.Notes,
        UpdatedAt = stoolLog.UpdatedAt,
        BristolStoolChartType = stoolLog.BristolStoolChartType,
    };

    // userId come from the logged-in user
    public static StoolLog ToModel(this StoolLogRequestDto dto, string userId) => new()
    {
        UserId = userId,
        BloodVisible = dto.BloodVisible,
        Difficulty = dto.Difficulty!.Value,
        OccurredAt = dto.OccurredAt,
        PainLevel = dto.PainLevel!.Value,
        Notes = dto.Notes,
        BristolStoolChartType = dto.BristolStoolChartType!.Value,
    };
}
