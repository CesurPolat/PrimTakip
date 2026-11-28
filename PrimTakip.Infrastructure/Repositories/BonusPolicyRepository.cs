using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Repositories;
using PrimTakip.Domain.Entities;
using PrimTakip.Infrastructure.Persistence;
using PrimTakip.Infrastructure.Repositories.Common;

namespace PrimTakip.Infrastructure.Repositories;

public sealed class BonusPolicyRepository(AppDbContext context)
    : BaseRepository<BonusPolicy>(context), IBonusPolicyRepository
{
    public Task<BonusPolicy?> GetActivePolicyAsync(CancellationToken cancellationToken = default) =>
        GetAll().AsNoTracking().SingleOrDefaultAsync(cancellationToken);
}
