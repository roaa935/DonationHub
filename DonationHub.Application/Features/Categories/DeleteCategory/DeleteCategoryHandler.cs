using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DonationHub.Application.Common.Caching;

namespace DonationHub.Application.Features.Categories.DeleteCategory;

public class DeleteCategoryHandler
    : IRequestHandler<DeleteCategoryCommand, Result<bool>>
{
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IAppDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public DeleteCategoryHandler(
        IGenericRepository<Category> categoryRepository,
        IAppDbContext context,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _categoryRepository = categoryRepository;
        _context = context;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result<bool>> Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);

        if (category is null)
            return Result<bool>.Failure(
                CategoryErrors.NotFound(request.Id));

        var hasCampaigns = await _context.Campaigns.AnyAsync(
            campaign => campaign.CategoryId == request.Id,
            cancellationToken);

        if (hasCampaigns)
            return Result<bool>.Failure(
                CategoryErrors.HasCampaigns);

        _categoryRepository.Remove(category);

        await _unitOfWork.CompleteAsync(cancellationToken);
        await _cacheService.RemoveByTagAsync("categories:list",cancellationToken);
        return Result<bool>.Success(true);
    }
}