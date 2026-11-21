
using MediatR;

namespace DonationHub.Application.Features.Authentication.TokenRefresh;

public record RefreshTokenCommand(RefreshTokenRequest Request)
    : IRequest<Common.Results.Result<AuthResponse>>;
