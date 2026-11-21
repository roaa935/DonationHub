
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Authentication.Logout;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Authentication.Logout;

public class LogoutCommandHandler
    : IRequestHandler<LogoutCommand, Result<bool>>
{
    private readonly IGenericRepository<RefreshToken> _refreshTokens;
    private readonly IRefreshTokenService _refresh;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IGenericRepository<RefreshToken> refreshTokens,
        IRefreshTokenService refresh,
        IUnitOfWork unitOfWork)
    {
        _refreshTokens = refreshTokens;
        _refresh = refresh;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(
        LogoutCommand command,
        CancellationToken cancellationToken)
    {
        
        var hash = _refresh.Hash(command.Request.RefreshToken);

        var token = await _refreshTokens.FirstOrDefaultAsync(
            x => x.TokenHash == hash, cancellationToken);

        var now = DateTime.UtcNow;

        if (token is null ||
            token.UserId != command.UserId ||
            !token.IsActive(now))
        {
            return InvalidToken();
        }

        token.Revoke(now);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static Result<bool> InvalidToken() =>
        Result<bool>.Failure(
            new Error("Auth.RefreshTokenInvalid",
                "Refresh token is invalid or expired.", 401));
}
