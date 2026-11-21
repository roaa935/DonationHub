namespace DonationHub.Application.Features.Categories;

public record UpdateCategoryResponse(
    Guid Id,
    string NameAr,
    string NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    byte[] RowVersion
);
