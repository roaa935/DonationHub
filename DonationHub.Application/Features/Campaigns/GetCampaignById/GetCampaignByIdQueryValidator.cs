using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public class GetCampaignByIdQueryValidator
    : AbstractValidator<GetCampaignByIdQuery>
{
    public GetCampaignByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .MaximumLength(10);
    }
}