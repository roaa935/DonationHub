
namespace DonationHub.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<IdentityUserData?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<IdentityUserData?> FindByIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> CheckPasswordAsync(Guid userId, string password, CancellationToken cancellationToken);

    Task<IdentityOperationResult> CreateAsync(
        IdentityUserData user,
        string password, CancellationToken cancellationToken);

    Task<IdentityOperationResult> AddToRoleAsync(
        Guid userId,
        string role, CancellationToken cancellationToken    );

    Task<IReadOnlyCollection<string>> GetRolesAsync(Guid userId, CancellationToken cancellationToken);
}
