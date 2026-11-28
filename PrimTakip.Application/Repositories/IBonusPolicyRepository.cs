using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Application.Repositories
{
    public interface IBonusPolicyRepository : IBaseRepository<BonusPolicy>
    {
        Task<BonusPolicy?> GetActivePolicyAsync(CancellationToken cancellationToken = default);
    }
}
