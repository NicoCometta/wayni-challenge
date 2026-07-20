using Template.Domain.Entities;

namespace Template.Domain.Persistance.Repositories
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
