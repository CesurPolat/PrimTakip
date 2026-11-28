using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Infrastructure.Persistence.Configurations;

namespace PrimTakip.Infrastructure.Persistence;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private const int MaxDeadlockAttempts = 4;

    public async Task<T> ExecuteSerializableAsync<T>(
        Func<Task<T>> operation, CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var transaction = await context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable, cancellationToken);
                var result = await operation();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch (Exception exception) when (IsDeadlock(exception))
            {
                context.ChangeTracker.Clear();
                if (attempt == MaxDeadlockAttempts)
                    throw new ConcurrentWriteException(
                        "Aynı anda başka bir kayıt işlemi yapıldı. Lütfen tekrar deneyin.", exception);

                await Task.Delay(TimeSpan.FromMilliseconds(30 * attempt + Random.Shared.Next(10, 40)), cancellationToken);
            }
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            HasDuplicateIndex(exception, "IX_Employees_RegistrationNumber") &&
            exception.Entries.Any(entry => entry.Entity is Employee))
        {
            throw new ConflictException("Bu sicil numarası zaten kullanılıyor.", exception);
        }
        catch (DbUpdateException exception) when (
            HasDuplicateIndex(exception, ProductionRecordConfiguration.ShiftIndexName) &&
            exception.Entries.Any(entry => entry.Entity is ProductionRecord))
        {
            throw new ConflictException("Bu personel için aynı tarih ve vardiyada üretim kaydı var.", exception);
        }
    }

    private static bool IsDeadlock(Exception exception)
    {
        // EF can wrap the SQL error in both a DbUpdateException and a transient failure exception.
        for (Exception? cause = exception; cause is not null; cause = cause.InnerException)
        {
            if (cause is SqlException { Number: 1205 })
                return true;
        }

        return false;
    }

    private static bool HasDuplicateIndex(DbUpdateException exception, string indexName) =>
        exception.InnerException is SqlException { Number: 2601 } sqlException &&
        sqlException.Message.Contains(indexName, StringComparison.Ordinal);
}
