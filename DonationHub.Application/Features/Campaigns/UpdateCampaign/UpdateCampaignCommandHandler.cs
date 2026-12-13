using DonationHub.Application.Common.Results;
using DonationHub.Application.Common.Authorization;
using DonationHub.Application.Options;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using DonationHub.Application.Common.Caching;
namespace DonationHub.Application.Features.Campaigns.UpdateCampaign;

public class UpdateCampaignCommandHandler
    : IRequestHandler<UpdateCampaignCommand, Result<CampaignDto>>
{
    private readonly IGenericRepository<Campaign> _campaignRepository;
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly DonationOptions _options;
    private readonly IAuthorizationService _authorizationService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICacheService _cacheService;
    public UpdateCampaignCommandHandler(
        IGenericRepository<Campaign> campaignRepository,
        IGenericRepository<Category> categoryRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IOptions<DonationOptions> options,
        IAuthorizationService authorizationService,
        IHttpContextAccessor httpContextAccessor,
        ICacheService cacheService)
    {
        _campaignRepository = campaignRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _options = options.Value;
        _authorizationService = authorizationService;
        _httpContextAccessor = httpContextAccessor;
        _cacheService = cacheService;
    }

    public async Task<Result<CampaignDto>> Handle(
        UpdateCampaignCommand request,
        CancellationToken cancellationToken)
    {
        var campaign = await _campaignRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (campaign is null)
            return Result<CampaignDto>.Failure(
                new Error("Campaign.NotFound", "Campaign not found.", 404));

        var user = _httpContextAccessor.HttpContext?.User;
        if(user is null)
        {
            return Result<CampaignDto>.Failure(new Error("Campaign.NotFound", "Campaign not found.", 404));
        }
        var auth = await _authorizationService.AuthorizeAsync(
            user,
            campaign,
            Policies.CampaignOwner);
        if (!auth.Succeeded)
            return Result<CampaignDto>.Failure(
                new Error("Campaign.NotFound", "Campaign not found.", 404));

        var category = await _categoryRepository.GetByIdAsync(
            request.CategoryId,
            cancellationToken);

        if (category is null)
            return Result<CampaignDto>.Failure(
                new Error("Category.NotFound", "Category not found.", 404));

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

        try
        {
            campaign.Update(
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                Money.Create(
                    request.GoalAmount,
                    _options.DefaultCurrency),
                request.EndDate,
                request.CategoryId,
                request.BannerFileName,
                nowUtc);

            
            _campaignRepository.SetOriginalValue(
                campaign,
                x => x.RowVersion,
                request.RowVersion);

            await _unitOfWork.CompleteAsync(cancellationToken);
            
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<CampaignDto>.Failure(
                new Error(
                    "Campaign.ConcurrencyConflict",
                    "Campaign was modified by another request.",
                    409));
        }
        catch (ArgumentException ex)
        {
            return Result<CampaignDto>.Failure(
                new Error(
                    "Campaign.EndDateInPast",
                    ex.Message,
                    400));
        }
        catch (InvalidOperationException ex)
        {
            return Result<CampaignDto>.Failure(
                new Error(
                    "Campaign.GoalBelowRaised",
                    ex.Message,
                    400));
        }
        // Invalidate cached data only after a successful update.
        await _cacheService.RemoveByTagAsync(
            $"campaign:details:{campaign.Id}",
            cancellationToken);

        await _cacheService.RemoveByTagAsync(
            "campaigns:list",
            cancellationToken);

        await _cacheService.RemoveByTagAsync(
            "campaigns:success-stories",
            cancellationToken);
        return Result<CampaignDto>.Success(
            new CampaignDto(
                campaign.Id,
                campaign.TitleAr,
                campaign.TitleEn,
                campaign.DescriptionAr,
                campaign.DescriptionEn,
                campaign.GoalAmount.Amount,
                campaign.RaisedAmount.Amount,
                campaign.GoalAmount.Currency,
                campaign.EndDate,
                campaign.CategoryId,
                campaign.BannerFileName,
                campaign.Status.ToString(),
                campaign.CreatedByUserId,
                campaign.CreatedAt,
                campaign.UpdatedAt,
                campaign.RowVersion));
    }
}