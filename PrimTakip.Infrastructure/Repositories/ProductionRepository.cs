using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Pagination;
using PrimTakip.Application.Repositories;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Infrastructure.Extensions;
using PrimTakip.Infrastructure.Persistence;
using PrimTakip.Infrastructure.Repositories.Common;

namespace PrimTakip.Infrastructure.Repositories;

public sealed class ProductionRepository(AppDbContext context)
    : BaseRepository<ProductionRecord>(context), IProductionRepository
{
    public Task<bool> ExistsAsync(
        int employeeId, DateOnly date, ShiftType shift, CancellationToken cancellationToken = default) =>
        AtShift(employeeId, date, shift).AnyAsync(cancellationToken);

    public Task<bool> ExistsAsync(
        int employeeId, DateOnly date, ShiftType shift, int excludedId, CancellationToken cancellationToken = default) =>
        AtShift(employeeId, date, shift).AnyAsync(record => record.Id != excludedId, cancellationToken);

    public Task<ProductionRecord?> GetWithEmployeeAsync(int id, CancellationToken cancellationToken = default) =>
        GetAll().Include(record => record.Employee).FirstOrDefaultAsync(record => record.Id == id, cancellationToken);

    public Task<ProductionRecord?> GetDeletedWithEmployeeAsync(int id, CancellationToken cancellationToken = default) =>
        Table.Include(record => record.Employee)
            .FirstOrDefaultAsync(record => record.Id == id && record.IsDeleted, cancellationToken);

    public Task<List<ProductionRecord>> ListDeletedAsync(CancellationToken cancellationToken = default) =>
        Table.AsNoTracking()
            .Where(record => record.IsDeleted)
            .Include(record => record.Employee)
            .OrderByDescending(record => record.ModifiedDate)
            .ThenByDescending(record => record.Id)
            .ToListAsync(cancellationToken);

    public Task<DateOnly?> GetEarliestDateAsync(int employeeId, CancellationToken cancellationToken = default) =>
        GetWhere(record => record.EmployeeId == employeeId)
            .MinAsync(record => (DateOnly?)record.Date, cancellationToken);

    public Task<List<ProductionTotalsDto>> GetNetTotalsAsync(
        DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default) =>
        GetWhere(record => record.Date >= startDate && record.Date <= endDate)
            .GroupBy(record => new { record.Date, record.Employee.Department })
            .Select(group => new ProductionTotalsDto(
                group.Key.Date,
                group.Key.Department,
                group.Sum(record => (long)record.ProducedQuantity - record.DefectiveQuantity)))
            .ToListAsync(cancellationToken);

    public Task<List<ProductionRecord>> GetRecentAsync(int count, CancellationToken cancellationToken = default) =>
        GetAll().AsNoTracking()
            .Include(record => record.Employee)
            .OrderByDescending(record => record.CreatedDate)
            .ThenByDescending(record => record.Id)
            .Take(count)
            .ToListAsync(cancellationToken);

    public Task<List<ProductionRecord>> ListAsync(
        string? search, DateOnly? date, ShiftType? shift, CancellationToken cancellationToken = default) =>
        MaterializeAsync(Filter(search, date, shift), cancellationToken);

    public Task<PagedResult<ProductionRecord>> GetPageAsync(
        string? search, DateOnly? date, ShiftType? shift, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default) =>
        ForList(Filter(search, date, shift)).ToPageAsync(pageNumber, pageSize, cancellationToken);

    private IQueryable<ProductionRecord> Filter(string? search, DateOnly? date, ShiftType? shift)
    {
        var query = GetAll();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(record => record.Employee.FullName.Contains(term) ||
                record.Employee.RegistrationNumber.Contains(term));
        }

        if (date.HasValue)
            query = query.Where(record => record.Date == date.Value);

        if (shift.HasValue)
            query = query.Where(record => record.Shift == shift.Value);

        return query;
    }

    public Task<List<ProductionRecord>> GetByMonthAsync(
        int year, int month, CancellationToken cancellationToken = default) =>
        GetByMonthAsync(year, month, null, cancellationToken);

    public Task<List<ProductionRecord>> GetByMonthAsync(
        int year, int month, Department? department, CancellationToken cancellationToken = default)
    {
        var query = InMonth(year, month);
        if (department.HasValue)
            query = query.Where(record => record.Employee.Department == department.Value);

        return MaterializeAsync(query, cancellationToken);
    }

    public Task<List<ProductionRecord>> GetByEmployeeAsync(
        int employeeId, int year, int month, CancellationToken cancellationToken = default) =>
        MaterializeAsync(InMonth(year, month).Where(record => record.EmployeeId == employeeId), cancellationToken);

    private IQueryable<ProductionRecord> AtShift(int employeeId, DateOnly date, ShiftType shift) =>
        GetWhere(record => record.EmployeeId == employeeId && record.Date == date && record.Shift == shift);

    private IQueryable<ProductionRecord> InMonth(int year, int month)
    {
        var first = new DateOnly(year, month, 1);
        var last = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        return GetWhere(record => record.Date >= first && record.Date <= last);
    }

    private static Task<List<ProductionRecord>> MaterializeAsync(
        IQueryable<ProductionRecord> query, CancellationToken cancellationToken) =>
        ForList(query).ToListAsync(cancellationToken);

    private static IOrderedQueryable<ProductionRecord> ForList(IQueryable<ProductionRecord> query) =>
        query.AsNoTracking()
            .Include(record => record.Employee)
            .OrderByDescending(record => record.Date)
            .ThenByDescending(record => record.Shift)
            .ThenByDescending(record => record.Id);
}
