
using DonationHub.Application.Persistence;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    //ct 
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(
     Func<CancellationToken, Task> operation,
     CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                await operation(cancellationToken);

                await CompleteAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return;
            }
            catch (DbUpdateConcurrencyException)
                when (attempt < maxAttempts)
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);

                _context.ChangeTracker.Clear();
            }
            catch
            {
                await transaction.RollbackAsync(
                    CancellationToken.None);

                throw;
            }
        }

        throw new InvalidOperationException(
            "The transaction could not be completed after retries.");
    }
}
