using OnlineShoppingDB.Domain.Entities;
using System.Linq;

namespace OnlineShoppingDB.Infrastructure.Persistence
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(OnlineShoppingDbContext db)
        {
            db.Database.EnsureCreated();

            if (!db.Products.Any())
            {
                db.Products.Add(new Product("Laptop", 4500m));
                db.Products.Add(new Product("Telefon", 2100m));
                db.Products.Add(new Product("Casti", 350m));
                await db.SaveChangesAsync();
            }
        }
    }
}
