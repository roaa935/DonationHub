
using MediatR;

namespace DonationHub.Application.Features.Authentication.GetCurrentUser;

public record GetMeQuery(Guid UserId)
    : IRequest<Common.Results.Result<UserProfileResponse>>;
