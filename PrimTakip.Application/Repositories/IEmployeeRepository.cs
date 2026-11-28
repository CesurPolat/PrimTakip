using PrimTakip.Application.Pagination;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Repositories
{
    public interface IEmployeeRepository : IBaseRepository<Employee>
    {
        Task<bool> ExistsByRegistrationNumberAsync(
            string registrationNumber,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByRegistrationNumberAsync(
            string registrationNumber,
            int excludedEmployeeId,
            CancellationToken cancellationToken = default);

        Task<int> CountAsync(CancellationToken cancellationToken = default);

        Task<List<Employee>> ListDeletedAsync(CancellationToken cancellationToken = default);

        Task<bool> RestoreAsync(int id, CancellationToken cancellationToken = default);

        Task<List<Employee>> ListAsync(
            string? search,
            Department? department,
            CancellationToken cancellationToken = default);

        Task<PagedResult<Employee>> GetPageAsync(
            string? search,
            Department? department,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<List<Employee>> GetByDepartmentAsync(
            Department department,
            CancellationToken cancellationToken = default);
    }
}
