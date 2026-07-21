using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Entities;
using Notifications.Domain.Persistance;
using Notifications.Domain.Persistance.Repositories;

namespace Notifications.Infrastructure.Persistance.Repositories
{
    public class ExampleRepository : IRepositoryAsync<Notification>
    {
        private readonly ApplicationDbContext _context;

        public ExampleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Notification entity)
        {
            await _context.Examples.AddAsync(entity);
        }

        public async Task DeleteAsync(Notification entity)
        {
            _context.Examples.Remove(entity);
        }
        public async Task UpdateAsync(Notification entity)
        {
            _context.Examples.Update(entity);
        }

        public Task<IQueryable<Notification>> GetAllAsync()
        {
            return Task.FromResult(_context.Examples.AsNoTracking().AsQueryable());
        }

        public Task<Notification?> GetAsync(Guid id)
        {
            return _context.Examples.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
