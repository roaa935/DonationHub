
using DonationHub.Application.Abstractions.Identity;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Authentication.Login;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identity;
    private readonly IGenericRepository<ApplicationUser> _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthSessionIssuer _sessionIssuer;

    public LoginCommandHandler(
        IIdentityService identity,
        IGenericRepository<ApplicationUser> users,
        IUnitOfWork unitOfWork,
        AuthSessionIssuer sessionIssuer)
    {
        _identity = identity;
        _users = users;
        _unitOfWork = unitOfWork;
        _sessionIssuer = sessionIssuer;
    }

    public async Task<Result<AuthResponse>> Handle(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;
        var identityUser = await _identity.FindByEmailAsync(
            request.Email.Trim(), cancellationToken);

        if (identityUser is null ||
            !await _identity.CheckPasswordAsync(identityUser.Id, request.Password, cancellationToken))
        {
            return Result<AuthResponse>.Failure(
                new Error("Auth.InvalidCredentials",
                    "Invalid email or password.", 401));
        }

        if (!identityUser.IsActive)
            return Result<AuthResponse>.Failure(
                new Error("Auth.AccountDeactivated",
                    "This account is deactivated.", 403));

        var user = await _users.GetByIdAsync(identityUser.Id, cancellationToken);

        if (user is null)
            throw new InvalidOperationException(
                "User domain record was not found.");

        var roles = await _identity.GetRolesAsync(identityUser.Id, cancellationToken);

        var response = await _sessionIssuer.IssueAsync(user, roles, cancellationToken: cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return Result<AuthResponse>.Success(response);
    }
}
