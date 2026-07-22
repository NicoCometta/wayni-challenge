using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Entities;
using Notifications.Domain.Persistance.Repositories;

namespace Notifications.Domain.Persistance
{
    public interface IUnitOfWork<T> where T : DbContext
    {
        IRepositoryAsync<TEntity> Repository<TEntity>() where TEntity : IEntityBase;
        void Commit();
        Task<int> CommitAsync();
    }
}
