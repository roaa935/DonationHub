
using MediatR;

namespace DonationHub.Application.Features.Authentication.Login;

public record LoginCommand(LoginRequest Request)
    : IRequest<Common.Results.Result<AuthResponse>>;
