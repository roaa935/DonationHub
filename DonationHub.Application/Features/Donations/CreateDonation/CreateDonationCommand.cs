using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.CreateDonation;

public record CreateDonationCommand(
    Guid CampaignId,
    decimal Amount,
    Guid DonorUserId
) : IRequest<Result<DonationDto>>;