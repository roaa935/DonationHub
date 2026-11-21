using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetCampaigns;

public class GetCampaignsQueryHandler
    : IRequestHandler<GetCampaignsQuery, IReadOnlyList<CampaignListItemDto>>
{
    private readonly IAppDbContext _context;

    public GetCampaignsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CampaignListItemDto>> Handle(
        GetCampaignsQuery request,
        CancellationToken cancellationToken)
    {
        var language = CampaignLanguage.Normalize(request.Language);

        return await _context.Campaigns
            .AsNoTracking()
            .Where(x => x.Status == CampaignStatus.Active)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new CampaignListItemDto(
                x.Id,
                language == "ar" ? x.TitleAr : x.TitleEn,
                language == "ar" ? x.DescriptionAr : x.DescriptionEn,
                x.GoalAmount.Amount,
                x.RaisedAmount.Amount,
                x.GoalAmount.Currency,
                x.EndDate,
                x.CategoryId,
                x.BannerFileName,
                x.Status.ToString()
            ))
            .ToListAsync(cancellationToken);
    }
}