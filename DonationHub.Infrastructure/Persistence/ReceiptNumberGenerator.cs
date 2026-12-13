using DonationHub.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Persistence;

public class ReceiptNumberGenerator : IReceiptNumberGenerator
{
    private readonly AppDbContext _context;

    public ReceiptNumberGenerator(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateAsync(
        int year,
        CancellationToken cancellationToken)
    {
        var sequence = await _context.Database
            .SqlQueryRaw<long>(
                "SELECT NEXT VALUE FOR dbo.DonationReceiptSequence AS Value")
            .SingleAsync(cancellationToken);

        return $"DN-{year}-{sequence:D6}";
    }
}