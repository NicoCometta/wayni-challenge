using Microsoft.EntityFrameworkCore;
using Template.Domain.Entities;

namespace Template.Domain.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Example> Examples { get; set; }
    }
}
