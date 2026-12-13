namespace DonationHub.Application.Abstractions;

public interface IReceiptNumberGenerator
{
    Task<string> GenerateAsync(
        int year,
        CancellationToken cancellationToken);
}