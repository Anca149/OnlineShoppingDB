using Microsoft.EntityFrameworkCore;
using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Infrastructure.Persistence
{
    public class OnlineShoppingDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public OnlineShoppingDbContext(DbContextOptions<OnlineShoppingDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OnlineShoppingDbContext).Assembly);
        }
    }
}