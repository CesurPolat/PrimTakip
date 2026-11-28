
using PrimTakip.Application.Pagination;
using PrimTakip.Domain.Common;
using System.Linq.Expressions;

namespace PrimTakip.Application.Repositories.Common
{
    public interface IBaseRepository<TEntity> where TEntity : BaseEntity
    {

        IQueryable<TEntity> GetAll();
        IQueryable<TEntity> GetWhere(Expression<Func<TEntity, bool>> predicate);
        Task<PagedResult<TEntity>> GetPageAsync<TKey>(
            int pageNumber,
            int pageSize,
            Expression<Func<TEntity, TKey>> orderBy,
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken cancellationToken = default);

        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity?> GetById(int id);
        Task<bool> IsExistAsync(Expression<Func<TEntity, bool>> predicate);
        bool IsExist(Expression<Func<TEntity, bool>> predicate);
        TEntity? FirstOrDefault(Expression<Func<TEntity, bool>> predicate);

        Task<bool> AddOrUpdateAsync(TEntity entity);

        Task<bool> AddAsync(TEntity entity);
        Task<bool> AddRangeAsync(List<TEntity> entities);
        bool Update(TEntity entity);
        bool UpdateRange(List<TEntity> entities);
        Task<bool> RemoveAsync(int id);
        bool Remove(TEntity entity);
        bool RemoveRange(List<TEntity> entities);
        bool RemoveRange(List<int> ids);
        bool RemoveWhere(Expression<Func<TEntity, bool>> predicate);
        bool RemoveHard(TEntity entity);
        Task<bool> RemoveHardAsync(int id);
        bool RemoveHardRange(List<int> ids);
        bool RemoveHardRange(List<TEntity> entities);
        Task<bool> RemoveHardWhere(Expression<Func<TEntity, bool>> predicate);
    }
}
