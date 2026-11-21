using DonationHub.Application.Common.Results;

namespace DonationHub.Application.Features.Campaigns;

public static class CampaignErrors
{
    public static readonly Error CategoryNotFound =
        new("Campaign.CategoryNotFound",
            "The selected category does not exist.", 404);

    public static readonly Error InvalidCampaignData =
        new("Campaign.InvalidData",
            "The campaign data is invalid.", 400);

    public static readonly Error CampaignNotFound =
        new("Campaign.NotFound",
            "Campaign was not found.", 404);

    public static readonly Error Unauthorized =
        new("Campaign.Unauthorized",
            "You are not allowed to perform this operation.", 403);
}