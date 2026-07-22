using Financial.Domain.Entities;

namespace Financial.Domain.Services
{
    public interface IService<T> where T : IEntityBase
    {
        IEnumerable<T> GetPaginated(int pageNumber, int pageSize);
        T GetById(Guid id);
        void Create(T entity);
        void Update(T entity);
        void Delete(Guid id);
        void SaveChanges();
    }
}
