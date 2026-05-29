using Microsoft.EntityFrameworkCore;

namespace Contracts.Abstractions.Entities;
public interface IUnitOfWork<TContext> : IAsyncDisposable where TContext : DbContext
{
    /// <summary>
    /// Call save change from db context
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
