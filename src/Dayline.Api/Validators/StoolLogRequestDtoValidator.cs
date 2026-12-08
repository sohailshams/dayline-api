using Dayline.Api.Dtos;
using FluentValidation;

namespace Dayline.Api.Validators;

public class StoolLogRequestDtoValidator : AbstractValidator<StoolLogRequestDto>
{
    public StoolLogRequestDtoValidator()
    {
        RuleFor(x => x.OccurredAt)
            .Cascade(CascadeMode.Stop) // stop at the first error
            .NotEmpty().WithMessage("OccurredAt is required.")
            .Must(d => d.Kind != DateTimeKind.Unspecified)
            .WithMessage("OccurredAt must include a time zone, such as Z.")
            .Must(d => d.ToUniversalTime() <= DateTime.UtcNow.AddMinutes(5))
            .WithMessage("OccurredAt cannot be in the future.");

        RuleFor(x => x.BristolStoolChartType)
        .NotNull().WithMessage("BristolStoolChartType is required.")
        .IsInEnum().WithMessage("BristolStoolChartType must be between 1 and 7.");
        RuleFor(x => x.Difficulty)
        .NotNull().WithMessage("Difficulty is required.")
        .IsInEnum();
        RuleFor(x => x.PainLevel)
        .NotNull().WithMessage("PainLevel is required.")
        .IsInEnum();
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}
