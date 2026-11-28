using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Repositories
{
    public interface IEmployeeRepository : IBaseRepository<Employee>
    {
        Task<bool> ExistsByRegistrationNumberAsync(
            string registrationNumber, CancellationToken cancellationToken = default);

        Task<List<Employee>> GetByDepartmentAsync(
            Department department, CancellationToken cancellationToken = default);
    }
}
