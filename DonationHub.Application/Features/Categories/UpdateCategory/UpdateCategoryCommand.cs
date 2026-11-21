using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Categories.UpdateCategory;

public record UpdateCategoryCommand(
    Guid Id,
    string NameAr,
    string NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    byte[] RowVersion
) : IRequest<Result<UpdateCategoryResponse>>;