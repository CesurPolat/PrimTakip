using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Infrastructure.Persistence;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqlException { Number: 2601 } sqlException &&
            sqlException.Message.Contains("IX_Employees_RegistrationNumber", StringComparison.Ordinal) &&
            exception.Entries.Any(entry => entry.Entity is Employee))
        {
            throw new ConflictException("Bu sicil numarası zaten kullanılıyor.", exception);
        }
    }
}
