using Microsoft.EntityFrameworkCore;

namespace court200.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Case> Cases { get; set; }
    }
}
