using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Authentication.Register;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256)
            .WithMessage(_ => _localizer["Validation.Required"].Value)
            .WithMessage(_ => _localizer["Validation.InvalidEmail"].Value)
            .WithMessage(_ => _localizer["Validation.MaximumLength", 256].Value);

        RuleFor(x => x.Request.FullName)
            .NotEmpty();

        RuleFor(x => x.Request.Password)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value)
            .MinimumLength(8)
            .WithMessage(_ => _localizer["Validation.MinimumLength", 8].Value)
            .Matches("[A-Z]")
            .WithMessage(_ => _localizer["Validation.UppercaseRequired"].Value)
            .Matches("[a-z]")
            .WithMessage(_ => _localizer["Validation.LowercaseRequired"].Value)
            .Matches("[0-9]")
            .WithMessage(_ => _localizer["Validation.DigitRequired"].Value);

        RuleFor(x => x.Request.PreferredLanguage)
            .Must(language =>
                string.IsNullOrWhiteSpace(language) ||
                language.Trim().ToLowerInvariant() is "en" or "ar")
            .WithMessage(_ => _localizer["Validation.PreferredLanguage"].Value);
    }
}