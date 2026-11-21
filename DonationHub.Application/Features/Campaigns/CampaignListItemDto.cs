namespace DonationHub.Application.Features.Campaigns;

public record CampaignListItemDto(
    Guid Id,
    string Title,
    string Description,
    decimal GoalAmount,
    decimal RaisedAmount,
    string Currency,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    string Status
);