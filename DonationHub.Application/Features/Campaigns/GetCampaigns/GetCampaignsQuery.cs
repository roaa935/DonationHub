using DonationHub.Application.Features.Campaigns;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetCampaigns;

public record GetCampaignsQuery(string? Language)
    : IRequest<IReadOnlyList<CampaignListItemDto>>;