using FilesManager.Domain.Entities;

namespace FilesManager.Domain.Persistance.Repositories
{
    public interface IRepositoryAsync<T> where T : IEntityBase
    {
        Task<T?> GetAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IQueryable<T>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    }
}
