using Microsoft.EntityFrameworkCore;
using Template.Domain.Entities;
using Template.Domain.Persistance.Repositories;

namespace Template.Domain.Persistance
{
    public interface IUnitOfWork<T> where T : DbContext
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : IEntityBase;
        void Commit();
        Task<int> CommitAsync();
    }
}
