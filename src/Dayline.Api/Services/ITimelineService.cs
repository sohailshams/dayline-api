using Dayline.Api.Dtos;

namespace Dayline.Api.Services;

public interface ITimelineService
{
    Task<IEnumerable<TimelineLogDto>> GetTimelineAsync(string userId, TimelineRequestDto timelineRequestDto);
}
