
namespace DonationHub.Application.Options;

public sealed class CacheOptions
{
    public const string SectionName = "CacheOptions";

    public int DefaultExpirationMinutes { get; init; } = 10;

    public int CampaignDetailsSlidingMinutes { get; init; } = 5;

    public int CampaignDetailsAbsoluteMinutes { get; init; } = 30;
}
