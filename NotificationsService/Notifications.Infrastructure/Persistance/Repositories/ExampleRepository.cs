using Microsoft.EntityFrameworkCore;
using Template.Domain.Entities;
using Template.Domain.Persistance;
using Template.Domain.Persistance.Repositories;

namespace Template.Infrastructure.Persistance.Repositories
{
    public class ExampleRepository : IRepositoryAsync<Example>
    {
        private readonly ApplicationDbContext _context;

        public ExampleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Example entity)
        {
            await _context.Examples.AddAsync(entity);
        }

        public async Task DeleteAsync(Example entity)
        {
            _context.Examples.Remove(entity);
        }
        public async Task UpdateAsync(Example entity)
        {
            _context.Examples.Update(entity);
        }

        public Task<IQueryable<Example>> GetAllAsync()
        {
            return Task.FromResult(_context.Examples.AsNoTracking().AsQueryable());
        }

        public Task<Example?> GetAsync(Guid id)
        {
            return _context.Examples.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
