using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.GetAllCategories;

public class GetAllCategoriesHandler
    : IRequestHandler<
        GetAllCategoriesQuery,
        Result<IReadOnlyList<CategoryResponse>>>
{
    private readonly IAppDbContext _context;

    public GetAllCategoriesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IReadOnlyList<CategoryResponse>>> Handle(
        GetAllCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(c => new CategoryResponse(
                c.Id,
                c.NameAr,
                c.NameEn,
                c.DescriptionAr,
                c.DescriptionEn))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CategoryResponse>>
            .Success(categories);
    }
}