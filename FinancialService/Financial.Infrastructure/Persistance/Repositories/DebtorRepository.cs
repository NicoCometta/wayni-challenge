using Financial.Domain.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Financial.Domain.Entities;
using Financial.Domain.Persistance;

namespace Financial.Infrastructure.Persistance.Repositories
{
    public class DebtorRepository : IRepositoryAsync<Debtor>
    {
        private readonly ApplicationDbContext _context;

        public DebtorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Debtor entity)
        {
            await _context.Debtors.AddAsync(entity);
        }

        public async Task DeleteAsync(Debtor entity)
        {
            _context.Debtors.Remove(entity);
        }
        public async Task UpdateAsync(Debtor entity)
        {
            _context.Debtors.Update(entity);
        }

        public Task<IQueryable<Debtor>> GetAllAsync()
        {
            return Task.FromResult(_context.Debtors.AsNoTracking().AsQueryable());
        }

        public Task<Debtor?> GetAsync(Guid id)
        {
            return _context.Debtors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
