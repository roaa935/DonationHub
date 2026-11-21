using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public class CreateCampaignCommandValidator
    : AbstractValidator<CreateCampaignCommand>
{
    public CreateCampaignCommandValidator()
    {
        RuleFor(x => x.TitleAr)
            .NotEmpty();

        RuleFor(x => x.TitleEn)
            .NotEmpty();

        RuleFor(x => x.DescriptionAr)
            .NotEmpty();

        RuleFor(x => x.DescriptionEn)
            .NotEmpty();

        RuleFor(x => x.GoalAmount)
            .GreaterThan(0)
            .WithErrorCode("Validation.Failed");

        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.CreatedByUserId)
            .NotEmpty();
    }
}