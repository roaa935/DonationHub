using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.GetCampaigns;

public class GetCampaignsQueryValidator
    : AbstractValidator<GetCampaignsQuery>
{
    public GetCampaignsQueryValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Language)
            .MaximumLength(10)
            .WithMessage(_ => _localizer["Validation.MaximumLength", 10].Value);

    }
}