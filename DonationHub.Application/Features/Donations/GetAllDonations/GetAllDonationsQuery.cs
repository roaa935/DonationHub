using DonationHub.Application.Common.Pagination;
using DonationHub.Domain.Enums;
using MediatR;

namespace DonationHub.Application.Features.Donations.GetAllDonations;

public record GetAllDonationsQuery(
    int Page = 1,
    int PageSize = 20,
    DonationStatus? Status = null,
    Guid? CampaignId = null,
    Guid? DonorId = null,
    DateTime? From = null,
    DateTime? To = null
) : IRequest<PagedList<DonationDto>>;