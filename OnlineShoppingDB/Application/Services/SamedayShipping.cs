using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Application.Services
{
    public class SamedayShipping : IShippingCalculator
    {
        public string Name => "Sameday";

        public decimal Calculate(ShoppingCart cart)
        {
            var subtotal = cart.GetTotal();
            if (subtotal > 500m) return 0m;
            return 20m;
        }
    }
}