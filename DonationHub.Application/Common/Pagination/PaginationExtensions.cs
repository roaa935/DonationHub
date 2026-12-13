
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Common.Pagination;

public static class PaginationExtensions
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    public static async Task<PagedList<T>> ToPagedListAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Step 1: Normalize pagination inputs
        page = Math.Max(page, 1);

        pageSize = pageSize <= 0
            ? DefaultPageSize
            : Math.Min(pageSize, MaxPageSize);

        // Step 2: Get total matching records
        var totalCount = await query.CountAsync(cancellationToken);

        // Step 3: Calculate how many records to skip
        var skip = (page - 1) * pageSize;

        // Step 4: Retrieve only the requested page
        var items = await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // Step 5: Return the paginated result
        return new PagedList<T>(
            items,
            page,
            pageSize,
            totalCount);
    }
}
