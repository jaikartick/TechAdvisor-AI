using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.Extensions.Logging;
using Npgsql;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Infrastructure.Persistence;
using TechAdvisorAI.Application.Common.Interfaces;
namespace TechAdvisorAI.Infrastructure.Orders;


public sealed class TransactionManager(TechAdvisorDbContext db, ILogger<TransactionManager> logger) : ITransactionManager
{
    public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken ct)
    {
        // Use a new scoped context per HTTP request. No automatic execution-strategy retries.
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var result = await operation(ct);
            await tx.CommitAsync(ct);
            return result;
        }
        catch (Exception ex)
        {
            try { await tx.RollbackAsync(CancellationToken.None); }
            catch (Exception rollbackError) when (rollbackError is not OperationCanceledException)
            {
                logger.LogWarning(rollbackError, "Commerce transaction rollback failed.");
                // Preserve original database/commit error; the request scope is discarded.
                // An ambiguous commit must be reconciled with the same idempotency key.
            }
            finally { db.ChangeTracker.Clear(); }
            if (IsRetryable(ex))
                throw new ConflictException("Concurrent commerce update. Retry with the same idempotency key.", ex);
            throw;
        }
    }
    private static bool IsRetryable(Exception ex)
    {
        for (Exception? current = ex; current is not null; current = current.InnerException)
            if (current is PostgresException pg &&
                pg.SqlState is PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.DeadlockDetected or PostgresErrorCodes.UniqueViolation)
                return true;
        return ex is DbUpdateConcurrencyException;
    }
}
