using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public class CreateCampaignCommandValidator
    : AbstractValidator<CreateCampaignCommand>
{
    public CreateCampaignCommandValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.TitleAr)
            .NotEmpty()
    .       WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.TitleEn)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.DescriptionAr)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.DescriptionEn)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.GoalAmount)
            .GreaterThan(0)
            .WithMessage(_ => _localizer["Validation.GreaterThan", 0].Value);

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.CreatedByUserId)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);
    }
}