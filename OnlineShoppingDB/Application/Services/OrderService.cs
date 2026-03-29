using OnlineShoppingDB.Domain.Entities;
using OnlineShoppingDB.Infrastructure.Repositories;

namespace OnlineShoppingDB.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        private readonly IOrderRepository _orders;
        private readonly IEnumerable<IShippingCalculator> _shippingCalculators;

        public OrderService(IUnitOfWork uow, IOrderRepository orders, IEnumerable<IShippingCalculator> shippingCalculators)
        {
            _uow = uow;
            _orders = orders;
            _shippingCalculators = shippingCalculators;
        }

        public async Task<Order> CheckoutAsync(ShoppingCart cart, string paymentMethod, string deliveryCompany)
        {
            if (cart.IsEmpty)
                throw new InvalidOperationException("Cosul este gol.");

            var calculator = _shippingCalculators
                .FirstOrDefault(c => c.Name.Equals(deliveryCompany, StringComparison.OrdinalIgnoreCase));

            if (calculator == null)
                throw new InvalidOperationException($"Unknown delivery company: {deliveryCompany}");

            var shippingCost = calculator.Calculate(cart);

            var order = new Order(cart.Items, shippingCost, paymentMethod, deliveryCompany);

            await _uow.BeginTransactionAsync();

            try
            {
                await _orders.AddAsync(order);
                await _orders.SaveChangesAsync();

                await _uow.CommitAsync();
                return order;
            }
            catch
            {
                await _uow.RollbackAsync();
                throw;
            }
        }
    }
}