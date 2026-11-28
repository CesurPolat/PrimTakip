
namespace PrimTakip.Application.Repositories.Common
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();

        Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken = default);
    }
}
