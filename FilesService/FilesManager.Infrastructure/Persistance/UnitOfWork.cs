using Microsoft.EntityFrameworkCore;
using FilesManager.Domain.Entities;
using FilesManager.Domain.Persistance;
using FilesManager.Domain.Persistance.Repositories;
using File = FilesManager.Domain.Entities.File;

namespace FilesManager.Infrastructure.Persistance
{
    public class UnitOfWork : IUnitOfWork<ApplicationDbContext>, IDisposable
    {
        private readonly DbContext _dbContext;
        private readonly Dictionary<Type, IRepository<IEntityBase>> _repositories = new Dictionary<Type, IRepository<IEntityBase>>();

        public IRepository<File> Files { get; set; }
        
        public UnitOfWork(ApplicationDbContext context, IRepository<File> fileRepository)
        {
            _dbContext = context;
            AddToDictionary<File>(fileRepository);
        }

        public IRepository<T> Repository<T>() where T : IEntityBase
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                throw new InvalidOperationException($"No repository found for type {type.Name}. Please ensure that the repository is registered in the UnitOfWork.");
            }

            return _repositories[type] as IRepository<T> ?? throw new InvalidOperationException($"The repository for type {type.Name} could not be cast to the expected type.");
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

        private void AddToDictionary<TEntity>(IRepository<TEntity> repository) where TEntity : IEntityBase
        {
            var type = typeof(TEntity);
            _repositories[type] = repository as IRepository<IEntityBase> ?? throw new InvalidOperationException($"The repository for type {type.Name} could not be added.");
        }

    }
}
