//i do have in the commen foulder result why donot just use that one instead of creating a new one
namespace DonationHub.Application.Abstractions.Identity;

public record IdentityErrorInfo(string Code, string Description);

public record IdentityOperationResult(
    bool Succeeded,
    IReadOnlyCollection<IdentityErrorInfo> Errors)
{
    public static IdentityOperationResult Success() =>
        new(true, Array.Empty<IdentityErrorInfo>());

    public static IdentityOperationResult Failure(
        IEnumerable<IdentityErrorInfo> errors) =>
        new(false, errors.ToArray());
}
