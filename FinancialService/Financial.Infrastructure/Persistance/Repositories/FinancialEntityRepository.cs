using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Persistance.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Financial.Infrastructure.Persistance.Repositories
{
    public class FinancialEntityRepository : IRepository<FinancialEntity>
    {
        private readonly ApplicationDbContext _dbContext;

        public FinancialEntityRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public FinancialEntity Get(Guid id)
        {
            return _dbContext.FinancialEntities.Find(id);
        }

        public IQueryable<FinancialEntity> GetAll()
        {
            return _dbContext.FinancialEntities;
        }

        public void Add(FinancialEntity entity)
        {
            _dbContext.FinancialEntities.Add(entity);
        }

        public void Update(FinancialEntity entity)
        {
            _dbContext.FinancialEntities.Update(entity);
        }

        public void Delete(FinancialEntity entity)
        {
            _dbContext.FinancialEntities.Remove(entity);
        }
    }
}
