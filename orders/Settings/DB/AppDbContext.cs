using _.Solution.Core.Entities;
namespace @_.Settings.DB;

public class AppDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
    {
    }
}