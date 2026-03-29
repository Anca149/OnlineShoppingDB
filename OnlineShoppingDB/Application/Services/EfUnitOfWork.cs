using OnlineShoppingDB.Infrastructure.Persistence;

namespace OnlineShoppingDB.Application.Services
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly OnlineShoppingDbContext _db;
        private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? _tx;

        public EfUnitOfWork(OnlineShoppingDbContext db)
        {
            _db = db;
        }

        public async Task BeginTransactionAsync()
        {
            _tx = await _db.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_tx != null)
            {
                await _tx.CommitAsync();
                await _tx.DisposeAsync();
                _tx = null;
            }
        }

        public async Task RollbackAsync()
        {
            if (_tx != null)
            {
                await _tx.RollbackAsync();
                await _tx.DisposeAsync();
                _tx = null;
            }
        }
    }
}