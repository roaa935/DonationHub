using DonationHub.Domain.Entities;

namespace DonationHub.Application.Features.Donations;

public record DonationDto(
    Guid Id,
    Guid CampaignId,
    Guid DonorUserId,
    decimal Amount,
    string Currency,
    string Status,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    string? ReceiptNumber,
    string CampaignTitleAr,
    string CampaignTitleEn
)
{
    public static DonationDto FromEntity(Donation donation)
    {
        return new DonationDto(
            donation.Id,
            donation.CampaignId,
            donation.DonorUserId,
            donation.Amount.Amount,
            donation.Amount.Currency,
            donation.Status.ToString(),
            donation.CreatedAt,
            donation.CompletedAt,
            donation.ReceiptNumber,
            donation.Campaign.TitleAr,
            donation.Campaign.TitleEn
        );
    }
}