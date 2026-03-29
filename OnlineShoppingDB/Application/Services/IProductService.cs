using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Application.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> SearchAsync(string term);
        Task<Product?> GetByIdAsync(int id);
        Task AddProductAsync(string name, decimal price);
        Task DeleteAsync(Product product);
        Task SaveChangesAsync();
    }
}