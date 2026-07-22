using Microsoft.EntityFrameworkCore;
using FilesManager.Domain.Entities;
using FilesManager.Domain.Persistance.Repositories;

namespace FilesManager.Domain.Persistance
{
    public interface IUnitOfWork<T> where T : DbContext
    {
        IRepositoryAsync<TEntity> Repository<TEntity>() where TEntity : IEntityBase;
        void Commit();
        Task<int> CommitAsync();
    }
}
