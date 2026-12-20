using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ShipCompany.Application.Models;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public static class DatabaseErrorTranslator
{
    private static readonly IReadOnlyDictionary<int, string> TriggerMessages = new Dictionary<int, string>
    {
        [51200] = "This vessel already has an overlapping voyage.",
        [51201] = "Existing cargo exceeds the capacity of the assigned vessel.",
        [51202] = "Only an agent assigned to a port on the voyage route can verify it.",
        [51203] = "Vessel capacity cannot be reduced below the active booked cargo.",
        [51204] = "The active cargo exceeds the capacity of the voyage vessel.",
        [51205] = "A port agent can handle shipments only on routes that include the assigned port.",
        [51206] = "An incident must be reported at the agent's assigned port.",
        [51207] = "An incident can be linked only to a shipment using that port.",
        [51208] = "A customer can file a claim only for their own shipment.",
        [51209] = "The crew assignment requires a certification valid on the voyage departure date.",
        [51210] = "A crew member cannot be assigned to overlapping voyages.",
        [51211] = "A user can have only one account role.",
        [51212] = "A user can have only one account role.",
        [51213] = "A user can have only one account role.",
        [51214] = "A user can have only one account role.",
        [51215] = "The active bookings exceed the capacity of the assigned voyage vessel.",
        [51216] = "The certification change would invalidate an existing crew assignment.",
        [51217] = "Only active crew members can hold upcoming voyage assignments.",
        [51218] = "Only active crew members can be assigned to upcoming voyages."
    };

    public static bool IsDatabaseException(Exception exception)
    {
        if (exception is DbUpdateException or SqlException) return true;
        if (exception is AggregateException aggregate && aggregate.InnerExceptions.Any(IsDatabaseException)) return true;
        return exception.InnerException is not null && IsDatabaseException(exception.InnerException);
    }

    public static async Task<OperationResult?> TrySaveChangesAsync(ShipCompanyDbContext db, string title)
    {
        try
        {
            await db.SaveChangesAsync();
            return null;
        }
        catch (Exception exception) when (IsDatabaseException(exception))
        {
            return ToOperationResult(exception, title);
        }
    }

    public static async Task<OperationResult?> TryCommitAsync(IDbContextTransaction transaction, string title)
    {
        try
        {
            await transaction.CommitAsync();
            return null;
        }
        catch (Exception exception) when (IsDatabaseException(exception))
        {
            return ToOperationResult(exception, title);
        }
    }

    public static async Task<OperationResult?> VerifyDeletedAsync<TEntity>(
        IQueryable<TEntity> records,
        Expression<Func<TEntity, bool>> predicate,
        string title) where TEntity : class
    {
        try
        {
            if (!await records.AsNoTracking().AnyAsync(predicate)) return null;
            return OperationResult.Failed("Failure", title, "SQL Server still returns this record after the delete request. Reload the workspace and retry.");
        }
        catch (Exception exception) when (IsDatabaseException(exception))
        {
            return ToOperationResult(exception, title);
        }
    }

    public static OperationResult ToOperationResult(Exception exception, string title)
    {
        var sqlException = FindSqlException(exception);
        if (sqlException is null)
        {
            return OperationResult.Failed("Failure", title, "The database did not confirm the requested change. Reload the workspace to verify its current state before retrying.");
        }

        var errors = sqlException.Errors.Cast<SqlError>().ToList();
        foreach (var error in errors)
        {
            if (TriggerMessages.TryGetValue(error.Number, out var triggerMessage))
            {
                return OperationResult.Failed("Conflict", title, triggerMessage);
            }
        }
        if (TriggerMessages.TryGetValue(sqlException.Number, out var primaryTriggerMessage))
        {
            return OperationResult.Failed("Conflict", title, primaryTriggerMessage);
        }

        var numbers = errors.Select(x => x.Number).ToHashSet();
        numbers.Add(sqlException.Number);
        if (numbers.Contains(2601) || numbers.Contains(2627))
        {
            return OperationResult.Failed("Conflict", title, "A record with the same primary key or unique value already exists. Use a different value and try again.");
        }
        if (numbers.Contains(547))
        {
            var message = string.Join(" ", errors.Select(x => x.Message));
            if (message.Contains("CHECK constraint", StringComparison.OrdinalIgnoreCase))
            {
                return OperationResult.Failed("Validation", title, "The submitted values violate a database check constraint. Verify status values, dates, amounts, and numeric ranges.");
            }
            if (message.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) || message.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase))
            {
                return OperationResult.Failed("Conflict", title, "A selected record is invalid or the record is still referenced by related data.");
            }
            return OperationResult.Failed("Conflict", title, "A database relationship or integrity rule rejected the change.");
        }
        if (numbers.Contains(515))
        {
            return OperationResult.Failed("Validation", title, "A required database field was missing. Complete all required values and try again.");
        }
        if (numbers.Contains(2628) || numbers.Contains(8152))
        {
            return OperationResult.Failed("Validation", title, "One or more submitted values exceed the maximum length allowed by the database.");
        }
        if (numbers.Contains(1205))
        {
            return OperationResult.Failed("Conflict", title, "SQL Server rolled back this change because of a concurrent operation. Reload the workspace and retry.");
        }
        if (numbers.Any(IsConnectionError))
        {
            return OperationResult.Failed("Failure", title, "SQL Server could not complete the operation. Verify the database connection and retry; no change was confirmed.");
        }
        return OperationResult.Failed("Failure", title, "SQL Server could not complete the operation. Review the submitted values, reload the workspace, and retry if the change is still needed.");
    }

    private static bool IsConnectionError(int number) => number is -2 or 2 or 40 or 53 or 64 or 233 or 258 or 4060 or 10053 or 10054 or 10060 or 10061 or 18456;

    private static SqlException? FindSqlException(Exception exception)
    {
        if (exception is SqlException sqlException) return sqlException;
        if (exception is AggregateException aggregate)
        {
            foreach (var inner in aggregate.InnerExceptions)
            {
                var result = FindSqlException(inner);
                if (result is not null) return result;
            }
        }
        return exception.InnerException is null ? null : FindSqlException(exception.InnerException);
    }
}
