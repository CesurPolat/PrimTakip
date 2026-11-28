using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Pagination;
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
        => GetWhere(CreateFilter(search, department))
            .AsNoTracking()
            .OrderBy(employee => employee.FullName)
            .ThenBy(employee => employee.Id)
            .ToListAsync(cancellationToken);

    public Task<PagedResult<Employee>> GetPageAsync(
        string? search,
        Department? department,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default) =>
        base.GetPageAsync(pageNumber, pageSize, employee => employee.FullName,
            CreateFilter(search, department), cancellationToken);

    private static Expression<Func<Employee, bool>> CreateFilter(string? search, Department? department)
    {
        var pattern = string.IsNullOrWhiteSpace(search)
            ? null
            : "%" + search.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[") + "%";

        return employee => (department == null || employee.Department == department)
            && (pattern == null || EF.Functions.Like(employee.FullName, pattern, "\\")
                || EF.Functions.Like(employee.RegistrationNumber, pattern, "\\"));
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
