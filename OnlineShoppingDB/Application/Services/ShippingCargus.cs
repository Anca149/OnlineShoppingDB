using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Application.Services
{
    public class ShippingCargus : IShippingCalculator
    {
        public string Name => "Cargus";

        public decimal Calculate(ShoppingCart cart)
        {
            var items = cart.Items.Count;
            return 10m + items * 2m;
        }
    }
}