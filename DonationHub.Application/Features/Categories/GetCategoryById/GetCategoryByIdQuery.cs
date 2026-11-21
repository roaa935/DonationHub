using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id) : IRequest<Result<CategoryResponse>>;