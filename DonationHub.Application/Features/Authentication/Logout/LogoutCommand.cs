using MediatR;

namespace DonationHub.Application.Features.Authentication.Logout;

public record LogoutCommand(
    Guid UserId,
    LogoutRequest Request)
    : IRequest<Common.Results.Result<bool>>;