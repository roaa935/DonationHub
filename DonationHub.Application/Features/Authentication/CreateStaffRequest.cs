namespace DonationHub.Application.Features.Authentication;

public record CreateStaffRequest(
    string Email,
    string FullName,
    string Role
    );
