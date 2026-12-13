
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Domain.Enums;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetCampaigns;

public record GetCampaignsQuery(
    string? Language,
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    Guid? CategoryId = null,
    CampaignStatus? Status = null,
    string? SortBy = null,
    bool Descending = true
) : IRequest<PagedList<CampaignListItemDto>>;
