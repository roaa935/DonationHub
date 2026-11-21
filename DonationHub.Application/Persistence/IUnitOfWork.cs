using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Persistence
{
    public interface IUnitOfWork
    {
        //add ct 
        Task<int> CompleteAsync(CancellationToken cancellationToken);
        Task ExecuteInTransactionAsync(Func<CancellationToken,Task> operation, CancellationToken cancellationToken);

    }
}
