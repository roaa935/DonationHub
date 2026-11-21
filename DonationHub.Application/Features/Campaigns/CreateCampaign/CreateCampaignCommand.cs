using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public record CreateCampaignCommand(
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    Guid CreatedByUserId
) : IRequest<Result<CampaignDto>>;