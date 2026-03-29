namespace OnlineShoppingDB.Infrastructure.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task SaveChangesAsync();
        Task<Order?> GetByIdWithItemsAsync(int id);
    }
}