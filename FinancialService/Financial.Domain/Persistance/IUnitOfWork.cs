using Microsoft.EntityFrameworkCore;
using Financial.Domain.Entities;
using Financial.Domain.Persistance.Repositories;

namespace Financial.Domain.Persistance
{
    public interface IUnitOfWork<T> where T : DbContext
    {
        IRepositoryAsync<TEntity> Repository<TEntity>() where TEntity : IEntityBase;
        void Commit();
        Task<int> CommitAsync();
    }
}
