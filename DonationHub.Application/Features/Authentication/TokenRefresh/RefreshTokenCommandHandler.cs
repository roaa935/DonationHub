
using DonationHub.Application.Abstractions.Identity;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Authentication.TokenRefresh;

public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    private readonly TimeProvider _timeProvider;
    private readonly IIdentityService _identity;
    private readonly IGenericRepository<ApplicationUser> _users;
    private readonly IGenericRepository<RefreshToken> _refreshTokens;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRefreshTokenService _refresh;
    private readonly AuthSessionIssuer _sessionIssuer;

    public RefreshTokenCommandHandler(
        IIdentityService identity,
        IGenericRepository<ApplicationUser> users,
        IGenericRepository<RefreshToken> refreshTokens,
        IUnitOfWork unitOfWork,
        IRefreshTokenService refresh,
        AuthSessionIssuer sessionIssuer,
        TimeProvider timeProvider)
    {
        _identity = identity;
        _users = users;
        _refreshTokens = refreshTokens;
        _unitOfWork = unitOfWork;
        _refresh = refresh;
        _sessionIssuer = sessionIssuer;
        _timeProvider = timeProvider;
    }

    public async Task<Result<AuthResponse>> Handle(
        RefreshTokenCommand command,
        CancellationToken cancellationToken)
    {
        
        // Hash the presented token before looking it up.
        var hash = _refresh.Hash(command.Request.RefreshToken);
        var oldToken = await _refreshTokens.FirstOrDefaultAsync(
            x => x.TokenHash == hash, cancellationToken);

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        if (oldToken is null || !oldToken.IsActive(now))
            return InvalidToken();

        var user = await _users.GetByIdAsync(oldToken.UserId, cancellationToken);
        var identityUser = await _identity.FindByIdAsync(oldToken.UserId, cancellationToken);

        if (user is null || identityUser is null)
            return InvalidToken();

        if (!identityUser.IsActive || !user.IsActive)
            return Result<AuthResponse>.Failure(
                new Error("Auth.AccountDeactivated",
                    "This account is deactivated.", 403));

        var roles = await _identity.GetRolesAsync(user.Id, cancellationToken);

        AuthResponse? response = null;

        await _unitOfWork.ExecuteInTransactionAsync(async (cancellationToken) =>
        {
            response = await _sessionIssuer.IssueAsync(
                user, roles, oldToken, cancellationToken);
        }, cancellationToken);

        return Result<AuthResponse>.Success(response!);
    }

    private static Result<AuthResponse> InvalidToken() =>
        Result<AuthResponse>.Failure(
            new Error("Auth.RefreshTokenInvalid",
                "Refresh token is invalid or expired.", 401));

    
}
