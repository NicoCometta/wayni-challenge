using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Financial.Infrastructure.Persistance.Repositories
{
    public class FinancialEntityRepository : IRepositoryAsync<FinancialEntity>
    {
        private readonly ApplicationDbContext _dbContext;

        public FinancialEntityRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public Task<FinancialEntity?> GetAsync(Guid id)
        {
            return _dbContext.FinancialEntities.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IQueryable<FinancialEntity>> GetAllAsync()
        {
            return _dbContext.FinancialEntities.AsQueryable();
        }

        public Task AddAsync(FinancialEntity entity)
        {
            return _dbContext.FinancialEntities.AddAsync(entity).AsTask();
        }

        public async Task UpdateAsync(FinancialEntity entity)
        {
            _dbContext.FinancialEntities.Update(entity);
        }

        public async Task DeleteAsync(FinancialEntity entity)
        {
            _dbContext.FinancialEntities.Remove(entity);
        }
    }
}
