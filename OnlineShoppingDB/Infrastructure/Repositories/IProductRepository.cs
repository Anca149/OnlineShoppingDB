using OnlineShoppingDB.Application.Services;
using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Infrastructure.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> SearchAsync(string term);
        Task<PagedResult<Product>> GetFilteredAsync(ProductFilter filter);
        Task AddAsync(Product product);
        Task DeleteAsync(Product product);
        Task SaveChangesAsync();
    }
}