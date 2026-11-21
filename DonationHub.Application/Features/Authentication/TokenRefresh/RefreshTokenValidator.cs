using FluentValidation;

namespace DonationHub.Application.Features.Authentication.TokenRefresh;

public class RefreshTokenValidator
    : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator()
    {
        RuleFor(x => x.Request.RefreshToken)
            .NotEmpty()
            .WithMessage("Refresh token is required.");
    }
}