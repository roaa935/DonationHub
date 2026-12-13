using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Authentication.Logout;

public class LogoutValidator : AbstractValidator<LogoutCommand>
{
    public LogoutValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Request.RefreshToken)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value)
            .WithMessage("Refresh token is required.");

        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

    }
}