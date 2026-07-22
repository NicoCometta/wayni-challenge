using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Entities;

namespace Notifications.Domain.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Notification> Notifications { get; set; }
    }
}
