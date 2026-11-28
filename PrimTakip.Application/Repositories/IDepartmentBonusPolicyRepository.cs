using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Application.Repositories;

public interface IDepartmentBonusPolicyRepository : IBaseRepository<DepartmentBonusPolicy>
{
    Task<List<DepartmentBonusPolicy>> ListThroughAsync(DateOnly date, CancellationToken cancellationToken = default);
}
