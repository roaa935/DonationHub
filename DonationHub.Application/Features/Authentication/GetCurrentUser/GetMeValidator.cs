using FluentValidation;
using Microsoft.Extensions.Localization;
using DonationHub.Application.Common.Localization;


namespace DonationHub.Application.Features.Authentication.GetCurrentUser;

public class GetMeValidator : AbstractValidator<GetMeQuery>
{
    public GetMeValidator(IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(_ => localizer["Validation.Required"].Value);
    }
}