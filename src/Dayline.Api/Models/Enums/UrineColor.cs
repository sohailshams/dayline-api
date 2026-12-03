using System.Text.Json.Serialization;

namespace Dayline.Api.Models.Enums;

public enum UrineColor
{
    Normal,

    [JsonStringEnumMemberName("Pale Yellow")]
    PaleYellow,
    Yellow,

    [JsonStringEnumMemberName("Dark Yellow")]
    DarkYellow,
    Amber,
    Orange,
    Brown,
    Red,
    Pink,
    Cloudy
}
