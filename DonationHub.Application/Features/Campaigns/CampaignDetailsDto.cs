namespace DonationHub.Application.Features.Campaigns;

public record CampaignDetailsDto(
    Guid Id,
    string Title,
    string Description,
    decimal GoalAmount,
    decimal RaisedAmount,
    string Currency,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    string Status,
    Guid CreatedByUserId,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    decimal ProgressPercent,
    int DaysLeft
);