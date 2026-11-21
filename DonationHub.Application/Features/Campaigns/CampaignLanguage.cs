namespace DonationHub.Application.Features.Campaigns;

public static class CampaignLanguage
{
    public static string Normalize(string? language)
    {
        return language?.Trim().ToLowerInvariant() switch
        {
            "ar" => "ar",
            "en" => "en",
            _ => "en"
        };
    }
}