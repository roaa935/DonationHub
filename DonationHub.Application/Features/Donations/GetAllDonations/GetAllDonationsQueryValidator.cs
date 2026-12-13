using FluentValidation;

namespace DonationHub.Application.Features.Donations.GetAllDonations;

public class GetAllDonationsQueryValidator
    : AbstractValidator<GetAllDonationsQuery>
{
    public GetAllDonationsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50);

        RuleFor(x => x.CampaignId)
            .Must(x => !x.HasValue || x.Value != Guid.Empty);

        RuleFor(x => x.DonorId)
            .Must(x => !x.HasValue || x.Value != Guid.Empty);

        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("To date must be greater than or equal to From date.");
    }
}