using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.GetCampaigns;

public class GetCampaignsQueryValidator
    : AbstractValidator<GetCampaignsQuery>
{
    public GetCampaignsQueryValidator()
    {
        RuleFor(x => x.Language)
            .MaximumLength(10);
    }
}