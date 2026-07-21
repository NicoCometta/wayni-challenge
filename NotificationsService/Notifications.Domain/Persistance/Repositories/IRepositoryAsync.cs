using Notifications.Domain.Entities;

namespace Notifications.Domain.Persistance.Repositories
{
    public interface IRepositoryAsync<T> where T : IEntityBase
    {
        Task<T?> GetAsync(Guid id);
        Task<IQueryable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}
