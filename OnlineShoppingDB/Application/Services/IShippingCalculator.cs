using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Application.Services
{
    public interface IShippingCalculator
    {
        string Name { get; }
        decimal Calculate(ShoppingCart cart);
    }
}