namespace Template.Infrastructure.Observability;

using FluentValidation;

public class OpenTelemetrySettingsValidator : AbstractValidator<OpenTelemetrySettings>
{
    public OpenTelemetrySettingsValidator()
    {
        RuleFor(x => x.PrometeusEndpoint)
            .NotEmpty().WithMessage("PrometeusEndpoint is required")
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .WithMessage("PrometeusEndpoint must be a valid URL");

        RuleFor(x => x.ServiceName)
            .NotEmpty().WithMessage("ServiceName is required");

        RuleFor(x => x.SamplingRatio)
            .InclusiveBetween(0, 100).WithMessage("SamplingRatio must be between 0 and 100");
    }
}