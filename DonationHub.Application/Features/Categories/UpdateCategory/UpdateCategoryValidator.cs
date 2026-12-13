using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Categories.UpdateCategory;

public class UpdateCategoryValidator
    : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.NameAr)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage(_ => _localizer["Validation.Required"].Value)
            .WithMessage(_ => _localizer["Validation.MaxLength", 100].Value);


        RuleFor(x => x.NameEn)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage(_ => _localizer["Validation.Required"].Value)
            .WithMessage(_ => _localizer["Validation.MaxLength", 100].Value);
    }
}