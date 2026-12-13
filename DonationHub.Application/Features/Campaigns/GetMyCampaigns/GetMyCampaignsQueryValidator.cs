using DonationHub.Application.Common.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.GetMyCampaigns;

public class GetMyCampaignsQueryValidator
    : AbstractValidator<GetMyCampaignsQuery>
{
    public GetMyCampaignsQueryValidator(IStringLocalizer<SharedResource> _localizer)
    {
        RuleFor(x => x.ManagerId)
            .NotEmpty()
            .WithMessage(_ => _localizer["Validation.Required"].Value);

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage(_ => _localizer["Validation.GreaterThanOrEqual", 1].Value);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50)
            .WithMessage(_ => _localizer["Validation.Range", 1, 50].Value);

        RuleFor(x => x.Search)
            .MaximumLength(200)
            .WithMessage(_ => _localizer["Validation.MaximumLength", 200].Value);

        RuleFor(x => x.SortBy)
            .Must(sortBy =>
                string.IsNullOrWhiteSpace(sortBy) ||
                new[] { "enddate", "raisedamount", "createdat" }
                    .Contains(sortBy.Trim().ToLowerInvariant()))
            .WithMessage(_ => _localizer["Validation.SortBy"].Value);
    }
}