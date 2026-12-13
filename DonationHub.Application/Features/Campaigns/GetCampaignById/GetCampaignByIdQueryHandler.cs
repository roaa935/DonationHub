using DonationHub.Application.Common.Caching;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Persistence;
using DonationHub.Application.Options;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public class GetCampaignByIdQueryHandler
    : IRequestHandler<
        GetCampaignByIdQuery,
        Result<CampaignDetailsDto>>
{
    private readonly IAppDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly TimeProvider _timeProvider;
    private readonly CacheOptions _cacheOptions;

    public GetCampaignByIdQueryHandler(
        IAppDbContext context,
        ICacheService cacheService,
        TimeProvider timeProvider,
        IOptions<CacheOptions> cacheOptions)
    {
        _context = context;
        _cacheService = cacheService;
        _timeProvider = timeProvider;
        _cacheOptions = cacheOptions.Value;
    }

    public async Task<Result<CampaignDetailsDto>> Handle(
        GetCampaignByIdQuery request,
        CancellationToken cancellationToken)
    {
        var language = CampaignLanguage.Normalize(request.Language);

        var cacheKey = $"campaigns:details:{request.Id}:{language}";
        var cacheTag = $"campaign:details:{request.Id}";

        var dto = await _cacheService.GetOrCreateAsync<CampaignDetailsDto?>(
            cacheKey,
            async ct =>
            {
                var campaign = await _context.Campaigns
                    .AsNoTracking()
                    .Where(x => x.Id == request.Id)
                    .Select(x => new
                    {
                        x.Id,
                        Title = language == "ar" ? x.TitleAr : x.TitleEn,
                        Description = language == "ar"
                            ? x.DescriptionAr
                            : x.DescriptionEn,
                        GoalAmount = x.GoalAmount.Amount,
                        RaisedAmount = x.RaisedAmount.Amount,
                        Currency = x.GoalAmount.Currency,
                        x.EndDate,
                        x.CategoryId,
                        x.BannerFileName,
                        Status = x.Status.ToString(),
                        x.CreatedByUserId,
                        x.CreatedAt,
                        x.UpdatedAt
                    })
                    .FirstOrDefaultAsync(ct);

                if (campaign is null)
                    return null;

                var now = _timeProvider.GetUtcNow().UtcDateTime;

                var progressPercent = Math.Min(
                    100m,
                    campaign.RaisedAmount / campaign.GoalAmount * 100m);

                var daysLeft = Math.Max(
                    0,
                    (int)Math.Ceiling(
                        (campaign.EndDate - now).TotalDays));

                return new CampaignDetailsDto(
                    campaign.Id,
                    campaign.Title,
                    campaign.Description,
                    campaign.GoalAmount,
                    campaign.RaisedAmount,
                    campaign.Currency,
                    campaign.EndDate,
                    campaign.CategoryId,
                    campaign.BannerFileName,
                    campaign.Status,
                    campaign.CreatedByUserId,
                    campaign.CreatedAt,
                    campaign.UpdatedAt,
                    progressPercent,
                    daysLeft);
            },
            new CacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(
                    _cacheOptions.CampaignDetailsSlidingMinutes),

                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(
                    _cacheOptions.CampaignDetailsAbsoluteMinutes),

                Tags = [cacheTag]
            },
            cancellationToken);

        if (dto is null)
        {
            return Result<CampaignDetailsDto>.Failure(
                new Error(
                    "Campaign.NotFound",
                    "Campaign not found.",
                    404));
        }

        return Result<CampaignDetailsDto>.Success(dto);
    }
}