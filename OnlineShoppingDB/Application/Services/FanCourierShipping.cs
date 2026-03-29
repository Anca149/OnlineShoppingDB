using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Application.Services
{
    public class FanCourierShipping : IShippingCalculator
    {
        public string Name => "FanCourier";

        public decimal Calculate(ShoppingCart cart)
        {
            var subtotal = cart.GetTotal();
            var value = subtotal * 0.02m;
            return value < 10m ? 10m : value;
        }
    }
}