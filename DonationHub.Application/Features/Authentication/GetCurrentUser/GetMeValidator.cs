using FluentValidation;

namespace DonationHub.Application.Features.Authentication.GetCurrentUser;

public class GetMeValidator : AbstractValidator<GetMeQuery>
{
    public GetMeValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required.");
    }
}