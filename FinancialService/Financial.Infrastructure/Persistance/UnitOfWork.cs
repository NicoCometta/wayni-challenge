using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financial.Infrastructure.Persistance
{
    public class UnitOfWork : IUnitOfWork<ApplicationDbContext>, IDisposable
    {
        private readonly DbContext _dbContext;
        private readonly Dictionary<Type, IRepositoryAsync<IEntityBase>> _repositories = new Dictionary<Type, IRepositoryAsync<IEntityBase>>();

        public UnitOfWork(ApplicationDbContext context, 
            IRepositoryAsync<Debtor> debtorRepository,
            IRepositoryAsync<FinancialEntity> financialEntityRepository)
        {
            _dbContext = context;
            AddToDictionary<Debtor>(debtorRepository);
            AddToDictionary<FinancialEntity>(financialEntityRepository);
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
            _repositories[type] = repository as IRepositoryAsync<IEntityBase> ?? throw new InvalidOperationException($"The repository for type {type.Name} could not be added.");
        }

    }
}
