using FluentValidation;

namespace DonationHub.Application.Features.Authentication.CreateStaff;

public class CreateStaffValidator
    : AbstractValidator<CreateStaffCommand>
{
    public CreateStaffValidator()
    {
        RuleFor(x => x.Request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Request.FullName)
            .NotEmpty();

        RuleFor(x => x.Request.Role)
            .NotEmpty();
    }
}