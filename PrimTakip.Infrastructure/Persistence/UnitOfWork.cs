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
    public async Task<T> ExecuteSerializableAsync<T>(
        Func<Task<T>> operation, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var result = await operation();
        await transaction.CommitAsync(cancellationToken);
        return result;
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

    private static bool HasDuplicateIndex(DbUpdateException exception, string indexName) =>
        exception.InnerException is SqlException { Number: 2601 } sqlException &&
        sqlException.Message.Contains(indexName, StringComparison.Ordinal);
}
