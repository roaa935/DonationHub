//
namespace DonationHub.Application.Abstractions.Identity;

public record IdentityUserData(
    Guid Id,
    string Email,
    string FullName,
    string PreferredLanguage,
    bool IsActive);
