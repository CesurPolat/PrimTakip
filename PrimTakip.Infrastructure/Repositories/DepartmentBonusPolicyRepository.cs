using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Repositories;
using PrimTakip.Domain.Entities;
using PrimTakip.Infrastructure.Persistence;
using PrimTakip.Infrastructure.Repositories.Common;

namespace PrimTakip.Infrastructure.Repositories;

public sealed class DepartmentBonusPolicyRepository(AppDbContext context)
    : BaseRepository<DepartmentBonusPolicy>(context), IDepartmentBonusPolicyRepository
{
    public Task<List<DepartmentBonusPolicy>> ListThroughAsync(DateOnly date, CancellationToken cancellationToken = default) =>
        GetWhere(policy => policy.EffectiveFrom <= date).AsNoTracking()
            .OrderByDescending(policy => policy.EffectiveFrom)
            .ThenByDescending(policy => policy.Id)
            .ToListAsync(cancellationToken);
}
