using MediatR;

namespace DonationHub.Application.Features.Authentication.CreateStaff;

public record CreateStaffCommand(CreateStaffRequest Request)
    : IRequest<Common.Results.Result<StaffCreationResponse>>;