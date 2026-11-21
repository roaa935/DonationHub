using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.GetCategoryById;

public class GetCategoryByIdHandler
    : IRequestHandler<GetCategoryByIdQuery, Result<CategoryResponse>>
{
    private readonly IAppDbContext _context;

    public GetCategoryByIdHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CategoryResponse>> Handle(
        GetCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoryResponse(
                c.Id,
                c.NameAr,
                c.NameEn,
                c.DescriptionAr,
                c.DescriptionEn))
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            return Result<CategoryResponse>.Failure(
                CategoryErrors.NotFound(request.Id));

        return Result<CategoryResponse>.Success(category);
    }
}