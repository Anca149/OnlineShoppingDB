using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Application.Services
{
    public interface IOrderService
    {
        Task<Order> CheckoutAsync(ShoppingCart cart, string paymentMethod, string deliveryCompany);
    }
}