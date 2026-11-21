
using DonationHub.Application.Abstractions.Identity;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Authentication.CreateStaff;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Authentication.CreateStaff;

public class CreateStaffCommandHandler
    : IRequestHandler<CreateStaffCommand, Result<StaffCreationResponse>>
{
    private readonly IIdentityService _identity;
    private readonly IGenericRepository<ApplicationUser> _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public CreateStaffCommandHandler(
        IIdentityService identity,
        IGenericRepository<ApplicationUser> users,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _identity = identity;
        _users = users;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result<StaffCreationResponse>> Handle(
        CreateStaffCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;
        var email = request.Email.Trim();
        var fullName = request.FullName.Trim();
        var role = request.Role.Trim();

        

        if (role is not ("Admin" or "CampaignManager"))
            return Failure("Auth.InvalidStaffRole",
                "Only Admin or CampaignManager can be created.", 400);
        var existingUser = await _identity.FindByEmailAsync(email, cancellationToken);
        if (existingUser != null)
            return Failure("Auth.EmailAlreadyExists",
                "Email is already registered.", 409);

        var temporaryPassword = TemporaryPasswordGenerator.Generate();
        var userId = Guid.NewGuid();
        var now =  _timeProvider.GetUtcNow().UtcDateTime; ;

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async cancellationToken =>
            {
                var createResult = await _identity.CreateAsync(
                    new IdentityUserData(
                        userId, email, fullName, "en", true),
                    temporaryPassword
                    , cancellationToken);

                if (!createResult.Succeeded)
                    throw new InvalidOperationException(
                        "Failed to create staff user: " +
                        string.Join("; ", createResult.Errors.Select(
                            e => e.Description)));

                var user = ApplicationUser.Create(
                    userId, email, email, fullName, "en", now);

                await _users.AddAsync(user, cancellationToken);

                var roleResult = await _identity.AddToRoleAsync(userId, role, cancellationToken);

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        "Failed to assign staff role: " +
                        string.Join("; ", roleResult.Errors.Select(
                            e => e.Description)));
            }, cancellationToken);
        }
        catch (InvalidOperationException)
        {
            // The transaction has already rolled back.
            throw;
        }

        return Result<StaffCreationResponse>.Success(
            new StaffCreationResponse(
                userId, email, fullName, role, temporaryPassword));
    }

    private static Result<StaffCreationResponse> Failure(
        string code, string message, int statusCode) =>
        Result<StaffCreationResponse>.Failure(
            new Error(code, message, statusCode));
}
