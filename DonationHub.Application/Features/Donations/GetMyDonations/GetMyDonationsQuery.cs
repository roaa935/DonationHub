using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Features.Donations;
using MediatR;

namespace DonationHub.Application.Features.Donations.GetMyDonations;

public record GetMyDonationsQuery(
    Guid DonorUserId,
    string? Language,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedList<DonationDto>>;