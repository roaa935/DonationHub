using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.CreateCategory;

public record CreateCategoryCommand(
    string NameAr,
    string NameEn,
    string? DescriptionAr,
    string? DescriptionEn
) : IRequest<Result<CategoryResponse>>;