using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Repositories;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Infrastructure.Persistence;
using PrimTakip.Infrastructure.Repositories.Common;

namespace PrimTakip.Infrastructure.Repositories;

public sealed class DepartmentBonusPolicyRepository(AppDbContext context)
    : BaseRepository<DepartmentBonusPolicy>(context), IDepartmentBonusPolicyRepository
{
    public Task<DepartmentBonusPolicy?> GetByDepartmentAsync(
        Department department, CancellationToken cancellationToken = default) =>
        GetAll().AsNoTracking().SingleOrDefaultAsync(policy => policy.Department == department, cancellationToken);

    public Task<List<DepartmentBonusPolicy>> ListAsync(CancellationToken cancellationToken = default) =>
        GetAll().AsNoTracking().ToListAsync(cancellationToken);
}
