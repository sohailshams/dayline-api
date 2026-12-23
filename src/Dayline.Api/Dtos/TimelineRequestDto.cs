namespace Dayline.Api.Dtos;

/// <summary>Optional date range for the timeline. Both omitted = the last 7 days.</summary>
public class TimelineRequestDto
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
