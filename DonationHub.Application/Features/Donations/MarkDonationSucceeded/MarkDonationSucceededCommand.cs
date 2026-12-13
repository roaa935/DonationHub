using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.MarkDonationSucceeded;

public record MarkDonationSucceededCommand(
    Guid DonationId
) : IRequest<Result<DonationDto>>;