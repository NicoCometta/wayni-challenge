using Microsoft.EntityFrameworkCore;

namespace FilesManager.Domain.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Entities.File> Files { get; set; }
    }
}
