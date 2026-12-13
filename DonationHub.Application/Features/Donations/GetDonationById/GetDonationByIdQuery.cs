using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.GetDonationById;

public record GetDonationByIdQuery(
    Guid DonationId,
    Guid CurrentUserId,
    bool IsAdmin
) : IRequest<Result<DonationDto>>;