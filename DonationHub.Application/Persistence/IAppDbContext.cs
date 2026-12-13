using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Persistence
{
    public interface IAppDbContext
    {
        DbSet<Category> Categories { get; }

        DbSet<Campaign> Campaigns { get; }
        DbSet<Donation> Donations { get; }

        Task<int> SaveChangesAsync( CancellationToken cancellationToken = default);
    }
}
