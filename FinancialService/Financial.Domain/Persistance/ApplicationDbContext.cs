using Financial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Financial.Domain.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Debtor> Debtors { get; set; }
        public DbSet<FinancialEntity> FinancialEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}
