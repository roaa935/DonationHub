using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign;

public class DeleteCampaignCommandHandler
    : IRequestHandler<DeleteCampaignCommand, Result<bool>>
{
    private readonly IGenericRepository<Campaign> _campaignRepository;
    private readonly IGenericRepository<Donation> _donationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public DeleteCampaignCommandHandler(
        IGenericRepository<Campaign> campaignRepository,
        IGenericRepository<Donation> donationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _campaignRepository = campaignRepository;
        _donationRepository = donationRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result<bool>> Handle(
        DeleteCampaignCommand request,
        CancellationToken cancellationToken)
    {
        var campaign = await _campaignRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (campaign is null)
            return Result<bool>.Failure(
                new Error("Campaign.NotFound", "Campaign not found.", 404));

        var hasDonations = await _donationRepository.AnyAsync(
            x => x.CampaignId == request.Id,
            cancellationToken);

        if (hasDonations)
            return Result<bool>.Failure(
                new Error(
                    "Campaign.HasDonations",
                    "Campaigns with donations cannot be deleted.",
                    409));

        try
        {
            campaign.SoftDelete(
                hasDonations,
                _timeProvider.GetUtcNow().UtcDateTime);

            await _unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return Result<bool>.Failure(
                new Error("Campaign.CannotDelete", ex.Message, 409));
        }

        return Result<bool>.Success(true);
    }
}