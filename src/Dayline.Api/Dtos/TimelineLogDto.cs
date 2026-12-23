using Dayline.Api.Models.Enums;

namespace Dayline.Api.Dtos;

/// <summary>One urine or stool log in the home page timeline.</summary>
public class TimelineLogDto
{
    /// <summary>"urine" or "stool".</summary>
    public string Type { get; set; } = null!;
    public Guid Id { get; set; }
    public DateTime OccurredAt { get; set; }
    public Severity Difficulty { get; set; }
    public Severity PainLevel { get; set; }
    public bool? BloodVisible { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    /// <summary>Urine logs only; null for stool.</summary>
    public UrineColor? Color { get; set; }

    /// <summary>Stool logs only; null for urine.</summary>
    public BristolStoolType? BristolStoolChartType { get; set; }
}
