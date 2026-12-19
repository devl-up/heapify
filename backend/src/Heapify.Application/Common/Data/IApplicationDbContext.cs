using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Heapify.Application.Common.Data;

public interface IApplicationDbContext
{
    DbSet<T> Set<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Runs raw SQL that returns <typeparamref name="T"/>. Interpolated values are sent as parameters.
    /// </summary>
    IQueryable<T> SqlQuery<T>(FormattableString sql);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}
