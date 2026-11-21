using DonationHub.Application.Options;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Entities;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Authentication;

public class AuthSessionIssuer
{
    private readonly IJwtTokenService _jwt;
    private readonly IRefreshTokenService _refresh;
    private readonly IGenericRepository<RefreshToken> _refreshTokens;
    private readonly JwtOptions _options;

    public AuthSessionIssuer(
        IJwtTokenService jwt,
        IRefreshTokenService refresh,
        IGenericRepository<RefreshToken> refreshTokens,
        IOptions<JwtOptions> options)
    {
        _jwt = jwt;
        _refresh = refresh;
        _refreshTokens = refreshTokens;
        _options = options.Value;
    }

    public async Task<AuthResponse> IssueAsync(
        ApplicationUser user,
        IReadOnlyCollection<string> roles,
        RefreshToken? tokenToRevoke = null,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var (plainToken, hash) = _refresh.Generate();

        var refreshExpiry = now.AddDays(
            _options.RefreshTokenExpiryDays);

        var newToken = RefreshToken.Create(
            user.Id,
            hash,
            now,
            refreshExpiry);

        // Revoke the old token only after the replacement is created.
        if (tokenToRevoke is not null)
            tokenToRevoke.Revoke(now, newToken.Id);

        await _refreshTokens.AddAsync(newToken, cancellationToken);

        var accessToken = _jwt.GenerateAccessToken(user, roles);

        return new AuthResponse(
            accessToken,
            plainToken,
            now.AddMinutes(_options.ExpiryMinutes),
            refreshExpiry);
    }
}
