namespace DonationHub.Application.Features.Campaigns;

public record CampaignResponse(
    Guid Id,
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    decimal RaisedAmount,
    string Currency,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    string Status
);