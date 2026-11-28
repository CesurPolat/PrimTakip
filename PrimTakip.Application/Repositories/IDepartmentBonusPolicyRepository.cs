using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Repositories
{
    public interface IDepartmentBonusPolicyRepository : IBaseRepository<DepartmentBonusPolicy>
    {
        Task<DepartmentBonusPolicy?> GetByDepartmentAsync(
            Department department, CancellationToken cancellationToken = default);

        Task<List<DepartmentBonusPolicy>> ListAsync(CancellationToken cancellationToken = default);
    }
}
