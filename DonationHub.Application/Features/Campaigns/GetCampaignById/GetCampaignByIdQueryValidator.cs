using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public class GetCampaignByIdQueryValidator
    : AbstractValidator<GetCampaignByIdQuery>
{
    public GetCampaignByIdQueryValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);


        RuleFor(x => x.Language)
            .MaximumLength(10)
            .WithMessage(_ => _localizer["Validation.MaximumLength", 10].Value);


    }
}