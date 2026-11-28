
namespace PrimTakip.Application.Repositories.Common
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}
