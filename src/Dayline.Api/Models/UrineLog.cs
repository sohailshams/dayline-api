using System.ComponentModel.DataAnnotations;
using Dayline.Api.Models.Enums;

namespace Dayline.Api.Models;

public class UrineLog
{
    public Guid Id { get; set; }

    [MaxLength(64)]
    public string UserId { get; set; } = null!;

    /// <summary>When it happened, in UTC.</summary>
    public DateTime OccurredAt { get; set; }

    public UrineColor Color { get; set; }
    /// <summary>Hesitancy / weak stream.</summary>
    public Severity Difficulty { get; set; }
    /// <summary>Pain or burning. None = no pain.</summary>
    public Severity PainLevel { get; set; }
    public bool? BloodVisible { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
