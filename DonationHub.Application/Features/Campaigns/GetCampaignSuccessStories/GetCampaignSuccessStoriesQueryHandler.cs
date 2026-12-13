using DonationHub.Application.Common.Caching;
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetCampaignSuccessStories;

public class GetCampaignSuccessStoriesQueryHandler
    : IRequestHandler<
        GetCampaignSuccessStoriesQuery,
        PagedList<CampaignListItemDto>>
{
    private readonly IAppDbContext _context;
    private readonly ICacheService _cacheService;

    private const string SuccessStoriesTag = "campaigns:success-stories";

    public GetCampaignSuccessStoriesQueryHandler(
        IAppDbContext context,
        ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<PagedList<CampaignListItemDto>> Handle(
        GetCampaignSuccessStoriesQuery request,
        CancellationToken cancellationToken)
    {
        var language = CampaignLanguage.Normalize(request.Language);
        var cacheKey = BuildCacheKey(request, language);

        return await _cacheService.GetOrCreateAsync(
            cacheKey,
            async ct =>
            {
                var query = _context.Campaigns
                    .AsNoTracking()
                    .Where(x => x.Status == CampaignStatus.Completed);

                if (!string.IsNullOrWhiteSpace(request.Search))
                {
                    var search = request.Search.Trim();

                    query = language == "ar"
                        ? query.Where(x => x.TitleAr.Contains(search))
                        : query.Where(x => x.TitleEn.Contains(search));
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

                var sortBy = request.SortBy?.Trim().ToLowerInvariant();

                var sorted = (sortBy, request.Descending) switch
                {
                    ("enddate", false) =>
                        query.OrderBy(x => x.EndDate)
                             .ThenBy(x => x.Id),

                    ("enddate", true) =>
                        query.OrderByDescending(x => x.EndDate)
                             .ThenBy(x => x.Id),

                    ("raisedamount", false) =>
                        query.OrderBy(x => x.RaisedAmount.Amount)
                             .ThenBy(x => x.Id),

                    ("raisedamount", true) =>
                        query.OrderByDescending(x => x.RaisedAmount.Amount)
                             .ThenBy(x => x.Id),

                    ("createdat", false) =>
                        query.OrderBy(x => x.CreatedAt)
                             .ThenBy(x => x.Id),

                    ("createdat", true) =>
                        query.OrderByDescending(x => x.CreatedAt)
                             .ThenBy(x => x.Id),

                    _ =>
                        query.OrderByDescending(x => x.CreatedAt)
                             .ThenBy(x => x.Id)
                };

                var projectedQuery = sorted.Select(x =>
                    new CampaignListItemDto(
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
                    ));

                return await projectedQuery.ToPagedListAsync(
                    request.Page,
                    request.PageSize,
                    ct);
            },
            new CacheEntryOptions
            {
                Tags = [SuccessStoriesTag]
            },
            cancellationToken);
    }

    private static string BuildCacheKey(
        GetCampaignSuccessStoriesQuery request,
        string language)
    {
        var search = string.IsNullOrWhiteSpace(request.Search)
            ? "all"
            : Uri.EscapeDataString(request.Search.Trim());

        var categoryId = request.CategoryId?.ToString() ?? "all";
        var status = request.Status?.ToString() ?? "all";

        var sortBy = string.IsNullOrWhiteSpace(request.SortBy)
            ? "default"
            : request.SortBy.Trim().ToLowerInvariant();

        return string.Join(":",
            "campaigns",
            "success-stories",
            language,
            $"page={request.Page}",
            $"size={request.PageSize}",
            $"search={search}",
            $"category={categoryId}",
            $"status={status}",
            $"sort={sortBy}",
            $"descending={request.Descending}");
    }
}