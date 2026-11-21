
using MediatR;

namespace DonationHub.Application.Features.Authentication.Register;

public record RegisterCommand(RegisterRequest Request)
    : IRequest<Common.Results.Result<AuthResponse>>;
