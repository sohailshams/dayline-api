using Dayline.Api.Dtos;
using FluentValidation;

namespace Dayline.Api.Validators;

public class TimelineRequestDtoValidator : AbstractValidator<TimelineRequestDto>
{
    private const int MaxRangeDays = 90;

    public TimelineRequestDtoValidator()
    {
        RuleFor(x => x.From)
            .Must(d => d!.Value.Kind != DateTimeKind.Unspecified)
            .When(x => x.From.HasValue)
            .WithMessage("From must include a time zone, such as Z.");

        RuleFor(x => x.To)
            .Must(d => d!.Value.Kind != DateTimeKind.Unspecified)
            .When(x => x.To.HasValue)
            .WithMessage("To must include a time zone, such as Z.");

        // Compare against the "to" the service will use: To if sent, otherwise now.
        RuleFor(x => x)
            .Must(x => x.From!.Value.ToUniversalTime() < (x.To?.ToUniversalTime() ?? DateTime.UtcNow))
            .When(x => x.From.HasValue)
            .WithMessage("From must be earlier than To.");

        RuleFor(x => x)
            .Must(x => (x.To?.ToUniversalTime() ?? DateTime.UtcNow) - x.From!.Value.ToUniversalTime() <= TimeSpan.FromDays(MaxRangeDays))
            .When(x => x.From.HasValue)
            .WithMessage($"The date range cannot be longer than {MaxRangeDays} days.");
    }
}
