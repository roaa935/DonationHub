using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Authentication.CreateStaff;

public class CreateStaffValidator
    : AbstractValidator<CreateStaffCommand>
{
    public CreateStaffValidator(IStringLocalizer<SharedResource> localizer)
    {
    
    RuleFor(x => x.Request.Email)
            .NotEmpty()
        .WithMessage(_ => localizer["Validation.Required"].Value)
        .EmailAddress()
        .WithMessage(_ => localizer["Validation.InvalidEmail"].Value)
        .MaximumLength(256)
        .WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);

        RuleFor(x => x.Request.FullName)
            .NotEmpty()
            .WithMessage(_ => localizer["Validation.Required"].Value);

        RuleFor(x => x.Request.Role)
            .NotEmpty()
            .WithMessage(_ => localizer["Validation.Required"].Value);
    }
}