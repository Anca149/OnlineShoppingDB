using OnlineShoppingDB.Domain.Entities;
using OnlineShoppingDB.Infrastructure.Repositories;

namespace OnlineShoppingDB.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Product>> GetAllAsync() => _repo.GetAllAsync();

        public Task<List<Product>> SearchAsync(string term) => _repo.SearchAsync(term);

        public Task<Product?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public async Task AddProductAsync(string name, decimal price)
        {
            var product = new Product(name, price);
            await _repo.AddAsync(product);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product)
        {
            await _repo.DeleteAsync(product);
            await _repo.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _repo.SaveChangesAsync();
    }
}