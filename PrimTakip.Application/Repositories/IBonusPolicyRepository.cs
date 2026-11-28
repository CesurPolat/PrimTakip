using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Application.Repositories;

public interface IBonusPolicyRepository : IBaseRepository<BonusPolicy>
{
    Task<List<BonusPolicy>> ListThroughAsync(DateOnly date, CancellationToken cancellationToken = default);
}
