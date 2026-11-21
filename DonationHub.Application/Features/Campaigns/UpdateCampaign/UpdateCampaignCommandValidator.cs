using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign;

public class UpdateCampaignCommandValidator
    : AbstractValidator<UpdateCampaignCommand>
{
    public UpdateCampaignCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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

        RuleFor(x => x.RowVersion)
            .NotEmpty()
            .WithErrorCode("Validation.Failed");
    }
}