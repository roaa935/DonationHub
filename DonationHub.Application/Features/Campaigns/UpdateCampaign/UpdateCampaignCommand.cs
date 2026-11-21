using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign;

public record UpdateCampaignCommand(
    Guid Id,
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    byte[] RowVersion
) : IRequest<Result<CampaignDto>>;