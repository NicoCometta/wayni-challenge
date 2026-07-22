using FilesManager.Domain.Persistance;
using FilesManager.Domain.Persistance.Repositories;
using File = FilesManager.Domain.Entities.File;

namespace FilesManager.Infrastructure.Persistance.Repositories
{
    public class FilesRepository : IRepositoryAsync<File>
    {
        private readonly ApplicationDbContext _context;

        public FilesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(File entity, CancellationToken cancellationToken = default)
        {
            await _context.Files.AddAsync(entity, cancellationToken);
        }

        public async Task DeleteAsync(File entity, CancellationToken cancellationToken = default)
        {
            await Task.FromResult(_context.Files.Remove(entity));
        }

        public async Task<IQueryable<File>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _context.Files.AsQueryable();
        }

        public async Task<File?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Files.FindAsync(id, cancellationToken);
        }

        public async Task UpdateAsync(File entity, CancellationToken cancellationToken = default)
        {            
            await Task.FromResult(_context.Files.Update(entity));
        }
    }
}