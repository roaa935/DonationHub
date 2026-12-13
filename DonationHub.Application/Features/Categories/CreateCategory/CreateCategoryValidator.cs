using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Categories.CreateCategory;

public class CreateCategoryValidator
    : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator(IStringLocalizer<SharedResource>localizer)
    {
        RuleFor(x => x.NameAr)
            .NotEmpty()
            .WithMessage(_ => localizer["Validation.Required"].Value)
            .MaximumLength(100)
            .WithMessage(_ => localizer["Validation.MaxLength", 100].Value);

        RuleFor(x => x.NameEn)
            .NotEmpty()
            .WithMessage(_ => localizer["Validation.Required"].Value)
            .MaximumLength(100)
            .WithMessage(_ => localizer["Validation.MaxLength", 100].Value);
    }
}