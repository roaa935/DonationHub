using FluentValidation;

namespace DonationHub.Application.Features.Donations.GetDonationById;

public class GetDonationByIdQueryValidator
    : AbstractValidator<GetDonationByIdQuery>
{
    public GetDonationByIdQueryValidator()
    {
        RuleFor(x => x.DonationId)
            .NotEmpty();

        RuleFor(x => x.CurrentUserId)
            .NotEmpty();
    }
}