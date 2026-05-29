using AerationSterilize.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AerationSterilize.Application.Behaviors;
public class TransactionPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
     where TRequest : notnull
{
    private readonly ApplicationDbContext _context; // SQL-SERVER-STRATEGY-1
    public TransactionPipelineBehavior(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!IsCommand()) // In case TRequest is QueryRequest just ignore
            return await next();

        #region ============== SQL-SERVER-STRATEGY-1 ==============

        // Use of an EF Core resiliency strategy when using multiple DbContexts within an explicit BeginTransaction():
        // https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency
        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            {
                var response = await next();
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return response;
            }
        });
        #endregion ============== SQL-SERVER-STRATEGY-1 ==============
    }
    /// <summary>
    ///  command is a command if its name ends with "Command". This is a convention, not a rule. You can change it as you like.
    /// </summary>
    /// <returns></returns>
    private bool IsCommand()
      => typeof(TRequest).Name.EndsWith("Command");
}
