using System.ComponentModel.DataAnnotations;
using Dayline.Api.Models.Enums;

namespace Dayline.Api.Dtos;

public class StoolLogDto
{
    public Guid Id { get; set; }

    [MaxLength(64)]
    public string UserId { get; set; } = null!;
    public DateTime OccurredAt { get; set; }
    public BristolStoolType BristolStoolChartType { get; set; }
    public Severity Difficulty { get; set; }
    public Severity PainLevel { get; set; }
    public bool? BloodVisible { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
