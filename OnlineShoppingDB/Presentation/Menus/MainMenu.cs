using System.Linq;
using OnlineShoppingDB.Application.Services;
using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Presentation.Menus
{
    public class MainMenu
    {
        private readonly IProductService _products;
        private readonly IOrderService _orders;

        public MainMenu(IProductService products, IOrderService orders)
        {
            _products = products;
            _orders = orders;
        }

        public async Task<IUser?> LoginAsync()
        {
            Console.WriteLine("\n=== Online Shopping ===");
            Console.WriteLine("1. Utilizator");
            Console.WriteLine("2. Administrator");
            Console.WriteLine("0. Iesire");

            var choice = Console.ReadLine();

            return choice switch
            {
                "1" => new RegularUser("Client", new RegularMenu(_products, _orders, Enumerable.Empty<IShippingCalculator>())),
                "2" => new AdminUser("Admin", new AdminMenu(_products)),
                _ => null
            };
        }
    }
}