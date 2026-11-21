using DonationHub.Application.Common.Results;
using DonationHub.Application.Options;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign;

public class UpdateCampaignCommandHandler
    : IRequestHandler<UpdateCampaignCommand, Result<CampaignDto>>
{
    private readonly IGenericRepository<Campaign> _campaignRepository;
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly DonationOptions _options;

    public UpdateCampaignCommandHandler(
        IGenericRepository<Campaign> campaignRepository,
        IGenericRepository<Category> categoryRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IOptions<DonationOptions> options)
    {
        _campaignRepository = campaignRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _options = options.Value;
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