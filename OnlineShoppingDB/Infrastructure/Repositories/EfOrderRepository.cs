using Microsoft.EntityFrameworkCore;
using OnlineShoppingDB.Infrastructure.Persistence;

namespace OnlineShoppingDB.Infrastructure.Repositories
{
    public class EfOrderRepository : IOrderRepository
    {
        private readonly OnlineShoppingDbContext _db;

        public EfOrderRepository(OnlineShoppingDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Order order)
        {
            await _db.Orders.AddAsync(order);
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();

        public Task<Order?> GetByIdWithItemsAsync(int id) =>
            _db.Orders
               .AsNoTracking()
               .Include(o => o.Items)
               .FirstOrDefaultAsync(o => o.Id == id);
    }
}