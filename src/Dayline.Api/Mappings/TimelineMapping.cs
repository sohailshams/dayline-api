using Dayline.Api.Dtos;
using Dayline.Api.Models;

namespace Dayline.Api.Mappings;

public static class TimelineMapping
{
    public static TimelineLogDto ToTimelineUrineLog(this UrineLog urineLog) => new()
    {
        Type = "urine",
        Id = urineLog.Id,
        OccurredAt = urineLog.OccurredAt,
        Difficulty = urineLog.Difficulty,
        PainLevel = urineLog.PainLevel,
        BloodVisible = urineLog.BloodVisible,
        Notes = urineLog.Notes,
        CreatedAt = urineLog.CreatedAt,
        UpdatedAt = urineLog.UpdatedAt,
        Color = urineLog.Color,
    };

    public static TimelineLogDto ToTimelineStoolLog(this StoolLog stoolLog) => new()
    {
        Type = "stool",
        Id = stoolLog.Id,
        OccurredAt = stoolLog.OccurredAt,
        Difficulty = stoolLog.Difficulty,
        PainLevel = stoolLog.PainLevel,
        BloodVisible = stoolLog.BloodVisible,
        Notes = stoolLog.Notes,
        CreatedAt = stoolLog.CreatedAt,
        UpdatedAt = stoolLog.UpdatedAt,
        BristolStoolChartType = stoolLog.BristolStoolChartType,
    };
}
