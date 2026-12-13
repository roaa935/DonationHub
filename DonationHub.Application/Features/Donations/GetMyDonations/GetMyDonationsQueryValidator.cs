using FluentValidation;

namespace DonationHub.Application.Features.Donations.GetMyDonations;

public class GetMyDonationsQueryValidator
    : AbstractValidator<GetMyDonationsQuery>
{
    public GetMyDonationsQueryValidator()
    {
        RuleFor(x => x.DonorUserId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50);
    }
}