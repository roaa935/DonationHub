using DonationHub.Application.Common.Results;
using DonationHub.Application.Options;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Options;
using DonationHub.Application.Common.Caching;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public class CreateCampaignCommandHandler
    : IRequestHandler<CreateCampaignCommand, Result<CampaignDto>>
{
    private readonly IGenericRepository<Campaign> _campaignRepository;
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly DonationOptions _donationOptions;
    private readonly ICacheService _cacheService;
    public CreateCampaignCommandHandler(
        IGenericRepository<Campaign> campaignRepository,
        IGenericRepository<Category> categoryRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ICacheService cacheService,
        IOptions<DonationOptions> donationOptions)
    {
        _campaignRepository = campaignRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _cacheService = cacheService;
        _donationOptions = donationOptions.Value;
    }

    public async Task<Result<CampaignDto>> Handle(
        CreateCampaignCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Check category existence
        var category = await _categoryRepository.GetByIdAsync(
            request.CategoryId,
            cancellationToken);

        if (category is null)
        {
            return Result<CampaignDto>.Failure(
                new Error(
                    "Category.NotFound",
                    "The specified category was not found.",
                    404));
        }

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

        // 2. Check end date to return the required specific error
        if (request.EndDate <= nowUtc)
        {
            return Result<CampaignDto>.Failure(
                new Error(
                    "Campaign.EndDateInPast",
                    "Campaign end date must be in the future.",
                    400));
        }

        // 3. Create Money value object
        var goalAmount = Money.Create(
            request.GoalAmount,
            _donationOptions.DefaultCurrency);

        // 4. Create rich Campaign entity
        var campaign = Campaign.Create(
            request.TitleAr,
            request.TitleEn,
            request.DescriptionAr,
            request.DescriptionEn,
            goalAmount,
            request.EndDate,
            request.CategoryId,
            request.BannerFileName,
            request.CreatedByUserId,
            nowUtc);

        // 5. Persist
        await _campaignRepository.AddAsync(
            campaign,
            cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);
        await _cacheService.RemoveByTagAsync("campaigns:list",cancellationToken);
        // 6. Return DTO
        var dto = new CampaignDto(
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
            campaign.RowVersion);

        return Result<CampaignDto>.Success(dto);
    }
}