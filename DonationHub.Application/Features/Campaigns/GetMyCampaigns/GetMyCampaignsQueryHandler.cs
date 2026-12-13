using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetMyCampaigns;

public class GetMyCampaignsQueryHandler
    : IRequestHandler<
        GetMyCampaignsQuery,
        PagedList<MyCampaignListItemDto>>
{
    private readonly IAppDbContext _context;

    public GetMyCampaignsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<MyCampaignListItemDto>> Handle(
        GetMyCampaignsQuery request,
        CancellationToken cancellationToken)
    {
        // Start with the authenticated manager's campaigns only.
        // No status filter: managers can see all their campaigns.
        var query = _context.Campaigns
            .AsNoTracking()
            .Where(x => x.CreatedByUserId == request.ManagerId);

        // Search both language fields because this endpoint returns both.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(x =>
                x.TitleAr.Contains(search) ||
                x.TitleEn.Contains(search));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(
                x => x.CategoryId == request.CategoryId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(
                x => x.Status == request.Status.Value);
        }

        // Whitelisted sorting.
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        var sorted = (sortBy, request.Descending) switch
        {
            ("enddate", false) =>
                query.OrderBy(x => x.EndDate).ThenBy(x => x.Id),

            ("enddate", true) =>
                query.OrderByDescending(x => x.EndDate).ThenBy(x => x.Id),

            ("raisedamount", false) =>
                query.OrderBy(x => x.RaisedAmount.Amount).ThenBy(x => x.Id),

            ("raisedamount", true) =>
                query.OrderByDescending(x => x.RaisedAmount.Amount).ThenBy(x => x.Id),

            ("createdat", false) =>
                query.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),

            _ =>
                query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
        };

        // Project both Arabic and English fields.
        var projectedQuery = sorted.Select(x =>
            new MyCampaignListItemDto(
                x.Id,
                x.TitleAr,
                x.TitleEn,
                x.DescriptionAr,
                x.DescriptionEn,
                x.GoalAmount.Amount,
                x.RaisedAmount.Amount,
                x.GoalAmount.Currency,
                x.EndDate,
                x.CategoryId,
                x.BannerFileName,
                x.Status.ToString()
            ));

        // Count and fetch the requested page in the database.
        return await projectedQuery.ToPagedListAsync(
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}