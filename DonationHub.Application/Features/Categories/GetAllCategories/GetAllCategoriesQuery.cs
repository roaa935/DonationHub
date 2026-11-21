using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.GetAllCategories;

public record GetAllCategoriesQuery : IRequest<Result<IReadOnlyList<CategoryResponse>>>;