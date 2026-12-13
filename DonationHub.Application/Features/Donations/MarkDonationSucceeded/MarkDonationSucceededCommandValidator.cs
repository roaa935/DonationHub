using FluentValidation;

namespace DonationHub.Application.Features.Donations.MarkDonationSucceeded;

public class MarkDonationSucceededCommandValidator
    : AbstractValidator<MarkDonationSucceededCommand>
{
    public MarkDonationSucceededCommandValidator()
    {
        RuleFor(x => x.DonationId)
            .NotEmpty();
    }
}