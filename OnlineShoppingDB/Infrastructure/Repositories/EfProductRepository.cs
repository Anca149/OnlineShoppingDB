using Microsoft.EntityFrameworkCore;
using OnlineShoppingDB.Application.Services;
using OnlineShoppingDB.Domain.Entities;
using OnlineShoppingDB.Infrastructure.Persistence;

namespace OnlineShoppingDB.Infrastructure.Repositories
{
    public class EfProductRepository : IProductRepository
    {
        private readonly OnlineShoppingDbContext _db;

        public EfProductRepository(OnlineShoppingDbContext db)
        {
            _db = db;
        }

        public Task<Product?> GetByIdAsync(int id) =>
            _db.Products.FirstOrDefaultAsync(p => p.Id == id);

        public Task<List<Product>> GetAllAsync() =>
            _db.Products.OrderBy(p => p.Id).ToListAsync();

        public Task<List<Product>> SearchAsync(string term) =>
            _db.Products
               .AsNoTracking()
               .Where(p => EF.Functions.Like(p.Name, $"%{term}%"))
               .OrderBy(p => p.Name)
               .ToListAsync();

        public async Task<PagedResult<Product>> GetFilteredAsync(ProductFilter filter)
        {
            var q = _db.Products.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Term))
                q = q.Where(p => EF.Functions.Like(p.Name, $"%{filter.Term}%"));

            if (filter.MinPrice.HasValue)
                q = q.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                q = q.Where(p => p.Price <= filter.MaxPrice.Value);

            // ordering
            if (!string.IsNullOrWhiteSpace(filter.OrderBy))
            {
                q = filter.OrderBy.ToLower() switch
                {
                    "price" => filter.Descending ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
                    "name" => filter.Descending ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name),
                    _ => q.OrderBy(p => p.Id)
                };
            }
            else
            {
                q = q.OrderBy(p => p.Id);
            }

            var total = await q.CountAsync();

            var page = filter.Page <= 0 ? 1 : filter.Page;
            var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

            var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<Product>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task AddAsync(Product product)
        {
            await _db.Products.AddAsync(product);
        }

        public Task DeleteAsync(Product product)
        {
            _db.Products.Remove(product);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}