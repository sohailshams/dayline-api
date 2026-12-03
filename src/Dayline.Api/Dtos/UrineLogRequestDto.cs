using System.ComponentModel.DataAnnotations;
using Dayline.Api.Models.Enums;

namespace Dayline.Api.Dtos;

public class UrineLogRequestDto
{
    public DateTime OccurredAt { get; set; }
    public UrineColor? Color { get; set; }
    public Severity? Difficulty { get; set; }
    public Severity? PainLevel { get; set; }
    public bool? BloodVisible { get; set; }
    public string? Notes { get; set; }
}
