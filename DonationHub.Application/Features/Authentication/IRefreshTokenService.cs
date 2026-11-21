namespace DonationHub.Application.Features.Authentication;

public interface IRefreshTokenService
{
    (string Token, string Hash) Generate();

    string Hash(string token);
}
