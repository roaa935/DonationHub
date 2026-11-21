using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.GetCampaignSuccessStories;

public class GetCampaignSuccessStoriesQueryValidator
    : AbstractValidator<GetCampaignSuccessStoriesQuery>
{
    public GetCampaignSuccessStoriesQueryValidator()
    {
        RuleFor(x => x.Language)
            .MaximumLength(10);
    }
}