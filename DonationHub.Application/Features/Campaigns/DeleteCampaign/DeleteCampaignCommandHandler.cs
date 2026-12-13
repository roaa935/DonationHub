using DonationHub.Application.Common.Authorization;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using DonationHub.Application.Common.Caching;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign;

public class DeleteCampaignCommandHandler
    : IRequestHandler<DeleteCampaignCommand, Result<bool>>
{
    private readonly IGenericRepository<Campaign> _campaignRepository;
    private readonly IGenericRepository<Donation> _donationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IAuthorizationService _authorizationService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICacheService _cacheService;
    public DeleteCampaignCommandHandler(
        IGenericRepository<Campaign> campaignRepository,
        IGenericRepository<Donation> donationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider, IAuthorizationService authorizationService
        , IHttpContextAccessor httpContextAccessor,
        ICacheService cacheService)
    {
        _campaignRepository = campaignRepository;
        _donationRepository = donationRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _authorizationService = authorizationService;
        _httpContextAccessor = httpContextAccessor;
        _cacheService = cacheService;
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

        var user = _httpContextAccessor.HttpContext?.User;
        if (user is null)
        {
            return Result<bool>.Failure(new Error("Campaign.NotFound", "Campaign not found.", 404));
        }
        var auth = await _authorizationService.AuthorizeAsync(
            user,
            campaign,
            Policies.CampaignOwner);
        if (!auth.Succeeded)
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

        // Invalidate cached data after successful soft deletion.
        await _cacheService.RemoveByTagAsync(
            $"campaign:details:{campaign.Id}",
            cancellationToken);

        await _cacheService.RemoveByTagAsync(
            "campaigns:list",
            cancellationToken);

        await _cacheService.RemoveByTagAsync(
            "campaigns:success-stories",
            cancellationToken);

        return Result<bool>.Success(true);
    }
}