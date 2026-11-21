using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public record GetCampaignByIdQuery(
    Guid Id,
    string? Language
) : IRequest<Result<CampaignDetailsDto>>;