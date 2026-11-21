using DonationHub.Application.Common.Results;

namespace DonationHub.Application.Features.Categories;

public static class CategoryErrors
{
    public static Error NotFound(Guid id) =>
        new( "Category.NotFound", $"Category with ID '{id}' was not found.", 404);

    public static Error NameArAlreadyExists =>
        new(
            "Category.NameArAlreadyExists",
            "A category with this Arabic name already exists.",
            409);

    public static Error NameEnAlreadyExists =>
        new(
            "Category.NameEnAlreadyExists",
            "A category with this English name already exists.",
            409);

    public static Error HasCampaigns =>
        new(
            "Category.HasCampaigns",
            "Cannot delete a category that has campaigns.",
            409);
    public static Error ConcurrencyConflict =>
    new(
        "Category.ConcurrencyConflict",
        "The category was modified by another user. Please reload and try again.",
        409);
}