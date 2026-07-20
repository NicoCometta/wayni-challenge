using Amazon.DynamoDBv2.DataModel;
using FilesManager.Domain.Persistance.Repositories;
using File = FilesManager.Domain.Entities.File;

namespace FilesManager.Infrastructure.Persistance.Repositories
{
    public class FilesRepository : IRepositoryAsync<File>
    {
        private readonly IDynamoDBContext _context;

        public FilesRepository(IDynamoDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync(File entity, CancellationToken cancellationToken = default)
        {
            await _context.SaveAsync(entity, cancellationToken);
        }

        public async Task DeleteAsync(File entity, CancellationToken cancellationToken = default)
        {
            await _context.DeleteAsync(entity, cancellationToken);
        }

        public async Task<IQueryable<File>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var files = await _context.ScanAsync<File>(new List<ScanCondition>()).GetRemainingAsync();
            return files.AsQueryable();
        }

        public async Task<File?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.LoadAsync<File>(id, cancellationToken);
        }

        public async Task UpdateAsync(File entity, CancellationToken cancellationToken = default)
        {
            await _context.SaveAsync(entity, cancellationToken);
        }
    }
}