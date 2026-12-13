using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Authentication.Login;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Request.Email)
            .NotEmpty()
        .WithMessage(_ => _localizer["Validation.Required"].Value)
        .EmailAddress()
        .WithMessage(_ => _localizer["Validation.InvalidEmail"].Value)
        .MaximumLength(256)
        .WithMessage(_ => _localizer["Validation.MaximumLength", 256].Value);

        RuleFor(x => x.Request.Password)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);
    }
}