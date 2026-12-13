using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Authentication.TokenRefresh;

public class RefreshTokenValidator
    : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Request.RefreshToken)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);
    }
}