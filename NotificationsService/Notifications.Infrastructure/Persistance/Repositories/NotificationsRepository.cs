using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Entities;
using Notifications.Domain.Persistance;
using Notifications.Domain.Persistance.Repositories;

namespace Notifications.Infrastructure.Persistance.Repositories
{
    public class NotificationsRepository : IRepositoryAsync<Notification>
    {
        private readonly ApplicationDbContext _context;

        public NotificationsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Notification entity)
        {
            await _context.Notifications.AddAsync(entity);
        }

        public async Task DeleteAsync(Notification entity)
        {
            _context.Notifications.Remove(entity);
        }
        public async Task UpdateAsync(Notification entity)
        {
            _context.Notifications.Update(entity);
        }

        public Task<IQueryable<Notification>> GetAllAsync()
        {
            return Task.FromResult(_context.Notifications.AsNoTracking().AsQueryable());
        }

        public Task<Notification?> GetAsync(Guid id)
        {
            return _context.Notifications.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);
        }
    }
}
