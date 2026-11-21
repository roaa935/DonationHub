using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetCampaignSuccessStories;

public record GetCampaignSuccessStoriesQuery(string? Language)
    : IRequest<IReadOnlyList<CampaignListItemDto>>;