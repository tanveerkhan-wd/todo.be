using Microsoft.EntityFrameworkCore;
namespace todo.Models
{
    public class SockSavvyDbContext : DbContext
    {
        public SockSavvyDbContext(DbContextOptions<SockSavvyDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
