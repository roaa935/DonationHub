
namespace DonationHub.Application.Common.Caching;

public static class CacheKeys
{
    public static class Tags
    {
        public const string CategoriesList = "categories:list";
        public const string CampaignsList = "campaigns:list";
        public const string CampaignDetails = "campaigns:details";
        public const string SuccessStories = "campaigns:stories";
    }

    public static string CategoriesList(string language)
        => $"categories:list:{NormalizeLanguage(language)}";

    public static string CampaignDetailsById(
        Guid campaignId,
        string language)
        => $"campaigns:details:{campaignId}:{NormalizeLanguage(language)}";

    public static string CampaignSuccessStories(
        Guid campaignId,
        string language)
        => $"campaigns:stories:{campaignId}:{NormalizeLanguage(language)}";

    public static string CampaignsList(
        string language,
        int page,
        int size,
        Guid? categoryId,
        string? status,
        string? search,
        string? sort)
    {
        return string.Join(":",
            "campaigns",
            "list",
            NormalizeLanguage(language),
            $"page={page}",
            $"size={size}",
            $"cat={categoryId?.ToString() ?? "all"}",
            $"status={NormalizeValue(status)}",
            $"search={NormalizeValue(search)}",
            $"sort={NormalizeValue(sort)}");
    }

    private static string NormalizeLanguage(string? language)
        => string.IsNullOrWhiteSpace(language)
            ? "en"
            : language.Trim().ToLowerInvariant();

    private static string NormalizeValue(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? "all"
            : Uri.EscapeDataString(value.Trim().ToLowerInvariant());
}
