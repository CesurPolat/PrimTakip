using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Pagination;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Repositories
{
    public interface IProductionRepository : IBaseRepository<ProductionRecord>
    {
        Task<bool> ExistsAsync(
            int employeeId, DateOnly date, ShiftType shift,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            int employeeId, DateOnly date, ShiftType shift, int excludedId,
            CancellationToken cancellationToken = default);

        Task<ProductionRecord?> GetWithEmployeeAsync(int id, CancellationToken cancellationToken = default);

        Task<ProductionRecord?> GetDeletedWithEmployeeAsync(int id, CancellationToken cancellationToken = default);

        Task<List<ProductionRecord>> ListDeletedAsync(CancellationToken cancellationToken = default);

        Task<DateOnly?> GetEarliestDateAsync(int employeeId, CancellationToken cancellationToken = default);

        Task<List<ProductionTotalsDto>> GetNetTotalsAsync(
            DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

        Task<List<ProductionRecord>> GetRecentAsync(int count, CancellationToken cancellationToken = default);

        Task<List<ProductionRecord>> ListAsync(
            string? search, DateOnly? date, ShiftType? shift, CancellationToken cancellationToken = default);

        Task<PagedResult<ProductionRecord>> GetPageAsync(
            string? search, DateOnly? date, ShiftType? shift, int pageNumber, int pageSize,
            CancellationToken cancellationToken = default);

        Task<List<ProductionRecord>> GetByMonthAsync(
            int year, int month, CancellationToken cancellationToken = default);

        Task<List<ProductionRecord>> GetByMonthAsync(
            int year, int month, Department? department, CancellationToken cancellationToken = default);

        Task<List<ProductionRecord>> GetByEmployeeAsync(
            int employeeId, int year, int month, CancellationToken cancellationToken = default);
    }
}
