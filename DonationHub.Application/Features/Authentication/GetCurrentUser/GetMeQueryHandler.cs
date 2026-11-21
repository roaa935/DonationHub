
using DonationHub.Application.Abstractions.Identity;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Authentication.GetCurrentUser;
using MediatR;

namespace DonationHub.Application.Features.Authentication.GetCurrentUser;

public class GetMeQueryHandler
    : IRequestHandler<GetMeQuery, Result<UserProfileResponse>>
{
    private readonly IIdentityService _identity;

    public GetMeQueryHandler(IIdentityService identity)
    {
        _identity = identity;
    }

    public async Task<Result<UserProfileResponse>> Handle(
        GetMeQuery query,
        CancellationToken cancellationToken)
    {
        var user = await _identity.FindByIdAsync(query.UserId, cancellationToken);

        if (user is null)
            return Result<UserProfileResponse>.Failure(
                new Error("Auth.InvalidCredentials",
                    "User was not found.", 401));

        var roles = await _identity.GetRolesAsync(user.Id, cancellationToken);

        return Result<UserProfileResponse>.Success(
            new UserProfileResponse(
                user.Id,
                user.Email,
                user.FullName,
                user.PreferredLanguage,
                roles));
    }
}
