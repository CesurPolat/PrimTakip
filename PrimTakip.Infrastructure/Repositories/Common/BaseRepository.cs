using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Pagination;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Common;
using PrimTakip.Infrastructure.Extensions;
using PrimTakip.Infrastructure.Persistence;

namespace PrimTakip.Infrastructure.Repositories.Common;

public abstract class BaseRepository<TEntity>(AppDbContext context) : IBaseRepository<TEntity>
    where TEntity : BaseEntity
{
    protected DbSet<TEntity> Table => context.Set<TEntity>();

    public IQueryable<TEntity> GetAll() => Table.Where(entity => !entity.IsDeleted);

    public IQueryable<TEntity> GetWhere(Expression<Func<TEntity, bool>> predicate) =>
        GetAll().Where(predicate);

    public Task<PagedResult<TEntity>> GetPageAsync<TKey>(
        int pageNumber,
        int pageSize,
        Expression<Func<TEntity, TKey>> orderBy,
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        var query = predicate is null ? GetAll() : GetWhere(predicate);
        return query.AsNoTracking()
            .OrderBy(orderBy)
            .ThenBy(entity => entity.Id)
            .ToPageAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate) =>
        GetAll().FirstOrDefaultAsync(predicate);

    public Task<TEntity?> GetById(int id) =>
        FirstOrDefaultAsync(entity => entity.Id == id);

    public Task<bool> IsExistAsync(Expression<Func<TEntity, bool>> predicate) =>
        GetAll().AnyAsync(predicate);

    public bool IsExist(Expression<Func<TEntity, bool>> predicate) =>
        GetAll().Any(predicate);

    public TEntity? FirstOrDefault(Expression<Func<TEntity, bool>> predicate) =>
        GetAll().FirstOrDefault(predicate);

    public async Task<bool> AddOrUpdateAsync(TEntity entity)
    {
        if (entity.Id == 0)
            return await AddAsync(entity);

        return Update(entity);
    }

    public async Task<bool> AddAsync(TEntity entity)
    {
        var entry = await Table.AddAsync(entity);
        return entry.State == EntityState.Added;
    }

    public async Task<bool> AddRangeAsync(List<TEntity> entities)
    {
        await Table.AddRangeAsync(entities);
        return true;
    }

    public bool Update(TEntity entity)
    {
        if (entity.Id == 0)
            return false;

        entity.ModifiedDate = DateTime.Now;
        var entry = context.Entry(entity);
        if (entry.State is EntityState.Unchanged or EntityState.Modified)
        {
            entry.Property(current => current.ModifiedDate).IsModified = true;
            return true;
        }

        return Table.Update(entity).State == EntityState.Modified;
    }

    public bool UpdateRange(List<TEntity> entities)
    {
        if (entities.Any(entity => entity.Id == 0))
            return false;

        var modifiedDate = DateTime.Now;
        foreach (var entity in entities)
            entity.ModifiedDate = modifiedDate;

        Table.UpdateRange(entities);
        return true;
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var entity = await GetById(id);
        return entity is not null && Remove(entity);
    }

    public bool Remove(TEntity entity)
    {
        if (entity.Id == 0)
            return false;

        entity.IsDeleted = true;
        return Update(entity);
    }

    public bool RemoveRange(List<TEntity> entities)
    {
        if (entities.Any(entity => entity.Id == 0))
            return false;

        foreach (var entity in entities)
            entity.IsDeleted = true;

        return UpdateRange(entities);
    }

    public bool RemoveRange(List<int> ids)
    {
        var distinctIds = ids.Distinct().ToArray();
        var entities = GetWhere(entity => distinctIds.Contains(entity.Id)).ToList();
        return entities.Count == distinctIds.Length && RemoveRange(entities);
    }

    public bool RemoveWhere(Expression<Func<TEntity, bool>> predicate) =>
        RemoveRange(GetWhere(predicate).ToList());

    public bool RemoveHard(TEntity entity)
    {
        Table.Remove(entity);
        return true;
    }

    public async Task<bool> RemoveHardAsync(int id)
    {
        var entity = await Table.FindAsync(id);
        return entity is not null && RemoveHard(entity);
    }

    public bool RemoveHardRange(List<int> ids)
    {
        var distinctIds = ids.Distinct().ToArray();
        var entities = Table.Where(entity => distinctIds.Contains(entity.Id)).ToList();
        return entities.Count == distinctIds.Length && RemoveHardRange(entities);
    }

    public bool RemoveHardRange(List<TEntity> entities)
    {
        Table.RemoveRange(entities);
        return true;
    }

    public async Task<bool> RemoveHardWhere(Expression<Func<TEntity, bool>> predicate)
    {
        var entities = await Table.Where(predicate).ToListAsync();
        return RemoveHardRange(entities);
    }
}
