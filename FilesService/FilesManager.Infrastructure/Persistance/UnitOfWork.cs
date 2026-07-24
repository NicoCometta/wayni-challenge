using Amazon.Runtime.Internal.Transform;
using FilesManager.Domain.Entities;
using FilesManager.Domain.Persistance;
using FilesManager.Domain.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using File = FilesManager.Domain.Entities.File;

namespace FilesManager.Infrastructure.Persistance
{
    public class UnitOfWork : IUnitOfWork<ApplicationDbContext>, IDisposable
    {
        private readonly DbContext _dbContext;
        private readonly Dictionary<Type, object> _repositories;

        public UnitOfWork(ApplicationDbContext context, IRepositoryAsync<File> fileRepository)
        {
            _dbContext = context;
            _repositories = new Dictionary<Type, object>();
            AddToDictionary<File>(fileRepository);
        }

        public IRepositoryAsync<T> Repository<T>() where T : IEntityBase
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                throw new InvalidOperationException($"No repository found for type {type.Name}. Please ensure that the repository is registered in the UnitOfWork.");
            }

            return _repositories[type] as IRepositoryAsync<T> ?? throw new InvalidOperationException($"The repository for type {type.Name} could not be cast to the expected type.");
        }

        public void Commit()
        {
            _dbContext.SaveChanges();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public Task<int> CommitAsync()
        {
            return _dbContext.SaveChangesAsync();
        }

        private void AddToDictionary<TEntity>(IRepositoryAsync<TEntity> repository) where TEntity : IEntityBase
        {
            var type = typeof(TEntity);
            
            if (!_repositories.ContainsKey(type))
            {
                _repositories.Add(type, repository);
            }
        }

    }
}
