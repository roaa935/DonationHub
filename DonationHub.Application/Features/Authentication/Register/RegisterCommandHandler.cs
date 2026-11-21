using DonationHub.Application.Abstractions.Identity;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;


using MediatR;

namespace  DonationHub.Application.Features.Authentication.Register;

public class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identity;
    private readonly IGenericRepository<ApplicationUser> _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthSessionIssuer _sessionIssuer;
    private readonly TimeProvider _timeProvider;

    public RegisterCommandHandler(
        IIdentityService identity,
        IGenericRepository<ApplicationUser> users,
        IUnitOfWork unitOfWork,
        AuthSessionIssuer sessionIssuer,
        TimeProvider timeProvider   )
    {
        _identity = identity;
        _users = users;
        _unitOfWork = unitOfWork;
        _sessionIssuer = sessionIssuer;
        _timeProvider = timeProvider;
    }

    public async Task<Result<AuthResponse>> Handle(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;
        var email = request.Email.Trim();

        if (await _identity.FindByEmailAsync(email, cancellationToken) is not null)
            return Result<AuthResponse>.Failure(
                new Error("Auth.EmailAlreadyExists",
                    "Email is already registered.", 409));

        var language = string.IsNullOrWhiteSpace(request.PreferredLanguage)
            ? "en"
            : request.PreferredLanguage.Trim().ToLowerInvariant();

        

        var userId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        AuthResponse? response = null;

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async (cancellationToken) =>
            {
                var identityResult = await _identity.CreateAsync(
                    new IdentityUserData(
                        userId, email, request.FullName.Trim(),
                        language, true),
                    request.Password, cancellationToken);

                if (!identityResult.Succeeded)
                {
                    var passwordErrors = identityResult.Errors
                        .Where(e => e.Code.StartsWith(
                            "Password", StringComparison.OrdinalIgnoreCase))
                        .Select(e => e.Description)
                        .ToArray();

                    var message = passwordErrors.Length > 0
                        ? string.Join("; ", passwordErrors)
                        : string.Join("; ", identityResult.Errors
                            .Select(e => e.Description));

                    throw new AuthException(
                        string.IsNullOrWhiteSpace(message)
                            ? "Auth.IdentityCreationFailed"
                            : message,
                        400);
                }

                var user = ApplicationUser.Create(
                    userId, email, email, request.FullName.Trim(),
                    language, now);

                await _users.AddAsync(user, cancellationToken);

                var roleResult = await _identity.AddToRoleAsync(
                    userId, "Donor", cancellationToken);

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        "Failed to assign Donor role: " +
                        string.Join("; ", roleResult.Errors.Select(e => e.Description)));

                response = await _sessionIssuer.IssueAsync(
                    user, new[] { "Donor" }, cancellationToken: cancellationToken);
            },cancellationToken);
        }
        catch (AuthException ex)
        {
            return Result<AuthResponse>.Failure(
                new Error("Auth.RegistrationFailed", ex.Code, ex.StatusCode));
        }

        return Result<AuthResponse>.Success(response!);
    }
}
