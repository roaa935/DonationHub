using FluentValidation;

namespace DonationHub.Application.Features.Donations.CreateDonation;

public class CreateDonationCommandValidator
    : AbstractValidator<CreateDonationCommand>
{
    public CreateDonationCommandValidator()
    {
        RuleFor(x => x.CampaignId)
            .NotEmpty()
            .WithMessage("Campaign ID is required.");

        RuleFor(x => x.DonorUserId)
            .NotEmpty()
            .WithMessage("Donor ID is required.");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Donation amount must be positive.");
    }
}