using CostY.MainService.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Database
{
    public class MainDbContext : DbContext
    {
        public DbSet<Operation> Operations { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Account> Accounts { get; set; }

        public MainDbContext(DbContextOptions<MainDbContext> options) : base(options) { }
    }
}
