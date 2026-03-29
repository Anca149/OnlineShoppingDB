using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OnlineShoppingDB.Infrastructure.Persistence
{
    public class OnlineShoppingDbContextFactory : IDesignTimeDbContextFactory<OnlineShoppingDbContext>
    {
        public OnlineShoppingDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<OnlineShoppingDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=OnlineShoppingDB;Trusted_Connection=True;");

            return new OnlineShoppingDbContext(optionsBuilder.Options);
        }
    }
}