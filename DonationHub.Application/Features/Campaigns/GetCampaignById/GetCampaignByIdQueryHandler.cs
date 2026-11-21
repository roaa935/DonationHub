using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetCampaignById;

public class GetCampaignByIdQueryHandler
    : IRequestHandler<
        GetCampaignByIdQuery,
        Result<CampaignDetailsDto>>
{
    private readonly IAppDbContext _context;
    private readonly TimeProvider _timeProvider;

    public GetCampaignByIdQueryHandler(
        IAppDbContext context,
        TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    public async Task<Result<CampaignDetailsDto>> Handle(
        GetCampaignByIdQuery request,
        CancellationToken cancellationToken)
    {
        var language = CampaignLanguage.Normalize(request.Language);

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
            .FirstOrDefaultAsync(cancellationToken);

        if (campaign is null)
        {
            return Result<CampaignDetailsDto>.Failure(
                new Error(
                    "Campaign.NotFound",
                    "Campaign not found.",
                    404));
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var progressPercent = Math.Min(
            100m,
            campaign.RaisedAmount / campaign.GoalAmount * 100m);

        var daysLeft = Math.Max(
            0,
            (int)Math.Ceiling(
                (campaign.EndDate - now).TotalDays));

        var dto = new CampaignDetailsDto(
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

        return Result<CampaignDetailsDto>.Success(dto);
    }
}