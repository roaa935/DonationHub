using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DonationHub.Application.Common.Caching;

namespace DonationHub.Application.Features.Categories.UpdateCategory;

public class UpdateCategoryHandler
    : IRequestHandler<UpdateCategoryCommand, Result<UpdateCategoryResponse>>
{
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IAppDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly ICacheService _cacheService;
    public UpdateCategoryHandler(
        IGenericRepository<Category> categoryRepository,
        IAppDbContext context,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ICacheService cacheService)
    {
        _categoryRepository = categoryRepository;
        _context = context;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _cacheService = cacheService;
    }

    public async Task<Result<UpdateCategoryResponse>> Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken );

        if (category is null)
            return Result<UpdateCategoryResponse>.Failure(
                CategoryErrors.NotFound(request.Id));
        _categoryRepository.SetOriginalValue(category, c => c.RowVersion, request.RowVersion);

        var nameAr = request.NameAr.Trim();
        var nameEn = request.NameEn.Trim();
       
        var arabicExists = await _context.Categories.AnyAsync(
            c => c.NameAr == nameAr && c.Id != request.Id,
            cancellationToken);

        if (arabicExists)
            return Result<UpdateCategoryResponse>.Failure(
                CategoryErrors.NameArAlreadyExists);

        var englishExists = await _context.Categories.AnyAsync(
            c => c.NameEn == nameEn && c.Id != request.Id,
            cancellationToken);

        if (englishExists)
            return Result<UpdateCategoryResponse>.Failure(
                CategoryErrors.NameEnAlreadyExists);

        category.Update(
            nameAr,
            nameEn,
            request.DescriptionAr,
            request.DescriptionEn,
            _timeProvider.GetUtcNow().UtcDateTime);
        try { await _unitOfWork.CompleteAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException)
        {
            return Result<UpdateCategoryResponse>.Failure(CategoryErrors.ConcurrencyConflict);
        }
        await _cacheService.RemoveByTagAsync("categories:list",cancellationToken);


        var response = new UpdateCategoryResponse(
            category.Id,
            category.NameAr,
            category.NameEn,
            category.DescriptionAr,
            category.DescriptionEn,
            category.RowVersion
            );

        return Result<UpdateCategoryResponse>.Success(response);
    }
}