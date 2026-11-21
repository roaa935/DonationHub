
using DonationHub.Application.Abstractions.Identity;
using Microsoft.AspNetCore.Identity;

namespace DonationHub.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationIdentityUser> _userManager;

    public IdentityService(
        UserManager<ApplicationIdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IdentityUserData?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(email);
        cancellationToken.ThrowIfCancellationRequested();

        return user is null ? null : Map(user);
    }

    public async Task<IdentityUserData?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByIdAsync(userId.ToString());
        cancellationToken.ThrowIfCancellationRequested();

        return user is null ? null : Map(user);
    }

    public async Task<bool> CheckPasswordAsync(
        Guid userId,
        string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(userId.ToString());
        cancellationToken.ThrowIfCancellationRequested();

        return user is not null &&
               await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<IdentityOperationResult> CreateAsync(
        IdentityUserData data,
        string password, CancellationToken cancellationToken)
    {

        var user = new ApplicationIdentityUser
        {
            Id = data.Id,
            UserName = data.Email,
            Email = data.Email,
            FullName = data.FullName,
            PreferredLanguage = data.PreferredLanguage,
            IsActive = data.IsActive,
            EmailConfirmed = true
        };
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.CreateAsync(user, password);
        cancellationToken.ThrowIfCancellationRequested();

        return result.Succeeded
            ? IdentityOperationResult.Success()
            : IdentityOperationResult.Failure(
                result.Errors.Select(e =>
                    new IdentityErrorInfo(e.Code, e.Description)));
    }

    public async Task<IdentityOperationResult> AddToRoleAsync(
        Guid userId,
        string role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return IdentityOperationResult.Failure(
            [
                new IdentityErrorInfo(
                    "UserNotFound",
                    "Identity user was not found.")
            ]);
        }
        cancellationToken.ThrowIfCancellationRequested();

        var result = await _userManager.AddToRoleAsync(user, role);
        cancellationToken.ThrowIfCancellationRequested();

        return result.Succeeded
            ? IdentityOperationResult.Success()
            : IdentityOperationResult.Failure(
                result.Errors.Select(e =>
                    new IdentityErrorInfo(e.Code, e.Description)));
    }

    public async Task<IReadOnlyCollection<string>> GetRolesAsync(
        Guid userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return Array.Empty<string>();
        //added a cast to IReadOnlyCollection<string> to avoid the error of type conversion from IList<string> to IReadOnlyCollection<string>
        cancellationToken.ThrowIfCancellationRequested();

        return (IReadOnlyCollection<string>)await _userManager.GetRolesAsync(user);
    }

    private static IdentityUserData Map(ApplicationIdentityUser user)
    {
        return new IdentityUserData(
            user.Id,
            user.Email!,
            user.FullName,
            user.PreferredLanguage,
            user.IsActive);
    }
}
