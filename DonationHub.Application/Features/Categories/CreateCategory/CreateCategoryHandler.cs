using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DonationHub.Application.Common.Caching;

namespace DonationHub.Application.Features.Categories.CreateCategory;

public class CreateCategoryHandler
    : IRequestHandler<CreateCategoryCommand, Result<CategoryResponse>>
{
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IAppDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly ICacheService _cacheService;
    public CreateCategoryHandler(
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

    public async Task<Result<CategoryResponse>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var nameAr = request.NameAr.Trim();
        var nameEn = request.NameEn.Trim();

        var arabicExists = await _context.Categories
            .AnyAsync(c => c.NameAr == nameAr, cancellationToken);

        if (arabicExists)
            return Result<CategoryResponse>.Failure(
                CategoryErrors.NameArAlreadyExists);

        var englishExists = await _context.Categories
            .AnyAsync(c => c.NameEn == nameEn, cancellationToken);

        if (englishExists)
            return Result<CategoryResponse>.Failure(
                CategoryErrors.NameEnAlreadyExists);

        var category = Category.Create(
            nameAr,
            nameEn,
            request.DescriptionAr,
            request.DescriptionEn,
            _timeProvider.GetUtcNow().UtcDateTime);
        //do we add cancellationToken to AddAsync and CompleteAsync?
        await _categoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);
        await _cacheService.RemoveByTagAsync("categories:list",cancellationToken);
        var response = new CategoryResponse(
            category.Id,
            category.NameAr,
            category.NameEn,
            category.DescriptionAr,
            category.DescriptionEn);

        return Result<CategoryResponse>.Success(response);
    }
}