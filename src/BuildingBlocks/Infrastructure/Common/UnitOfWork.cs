using Contracts.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace AerationSterilize.Persistence;
public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
{
    private readonly TContext _context;

    public UnitOfWork(TContext context)
    {
        _context = context;
    }

    async ValueTask IAsyncDisposable.DisposeAsync()
     => await _context.DisposeAsync();

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync();

}
