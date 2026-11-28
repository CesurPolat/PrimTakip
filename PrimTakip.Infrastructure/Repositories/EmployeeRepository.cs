using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Repositories;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Infrastructure.Persistence;
using PrimTakip.Infrastructure.Repositories.Common;

namespace PrimTakip.Infrastructure.Repositories;

public sealed class EmployeeRepository(AppDbContext context)
    : BaseRepository<Employee>(context), IEmployeeRepository
{
    public Task<bool> ExistsByRegistrationNumberAsync(
        string registrationNumber,
        CancellationToken cancellationToken = default)
    {
        return Table.AnyAsync(employee => employee.RegistrationNumber == registrationNumber, cancellationToken);
    }

    public Task<bool> ExistsByRegistrationNumberAsync(
        string registrationNumber,
        int excludedEmployeeId,
        CancellationToken cancellationToken = default)
    {
        return Table.AnyAsync(employee =>
            employee.Id != excludedEmployeeId && employee.RegistrationNumber == registrationNumber,
            cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        GetAll().CountAsync(cancellationToken);

    public Task<List<Employee>> ListAsync(
        string? search,
        Department? department,
        CancellationToken cancellationToken = default)
    {
        var query = GetAll().AsNoTracking();

        if (department is Department selectedDepartment)
            query = query.Where(employee => employee.Department == selectedDepartment);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var escapedSearch = search.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
            var pattern = "%" + escapedSearch + "%";

            query = query.Where(employee =>
                EF.Functions.Like(employee.FullName, pattern, "\\") ||
                EF.Functions.Like(employee.RegistrationNumber, pattern, "\\"));
        }

        return query.OrderBy(employee => employee.FullName)
            .ThenBy(employee => employee.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Employee>> ListDeletedAsync(CancellationToken cancellationToken = default)
    {
        return Table.AsNoTracking()
            .Where(employee => employee.IsDeleted)
            .OrderByDescending(employee => employee.ModifiedDate)
            .ThenBy(employee => employee.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> RestoreAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await Table.FirstOrDefaultAsync(
            employee => employee.Id == id && employee.IsDeleted, cancellationToken);

        if (employee is null)
            return false;

        employee.IsDeleted = false;
        return Update(employee);
    }

    public Task<List<Employee>> GetByDepartmentAsync(
        Department department,
        CancellationToken cancellationToken = default) =>
        ListAsync(null, department, cancellationToken);
}
