using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static void Seed(OnlineShoppingDbContext db)
        {
            // seed used by migrations
            // migration will insert seed data via SQL, keep method for runtime seeding if needed
            if (!db.Products.Any())
            {
                db.Products.AddRange(
                    new Product("Laptop", 4500m),
                    new Product("Telefon", 2100m),
                    new Product("Casti", 350m)
                );

                db.SaveChanges();
            }
        }

        public static void ForceSeed(OnlineShoppingDbContext db)
        {
            // remove existing products and reseed sample data
            var existing = db.Products.ToList();
            if (existing.Any())
            {
                db.Products.RemoveRange(existing);
                db.SaveChanges();
            }

            db.Products.AddRange(
                new Product("Laptop", 4500m),
                new Product("Telefon", 2100m),
                new Product("Casti", 350m)
            );

            db.SaveChanges();
        }
    }
}