using FilesManager.Domain.Entities;

namespace FilesManager.Domain.Persistance.Repositories
{
    public interface IRepository<T> where T : IEntityBase
    {
        T Get(Guid id);
        IQueryable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
