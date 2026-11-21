using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DonationHub.Application.Persistence
{
    public interface IGenericRepository<T> where T : class
    {
        //how to add ct here and the imploimtaion 
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<T?> FirstOrDefaultAsync( Expression<Func<T, bool>> predicate, CancellationToken cancellationToken);

        Task AddAsync(T entity, CancellationToken cancellationToken);
        //ef core does not have async update and delete methods, so we don't need to add cancellation token here
        void Update(T entity);
        void Remove(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken);

        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken);
        //
        void SetOriginalValue<TProperty>(T entity,Expression<Func<T, TProperty>> property,TProperty value);
    }
}

