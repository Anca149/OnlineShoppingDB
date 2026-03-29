using System.Linq;
using OnlineShoppingDB.Domain.Entities;
using OnlineShoppingDB.Presentation.Menus;

namespace OnlineShoppingDB.Application.Services
{
    public class UserService
    {
        private readonly IProductService _products;
        private readonly IOrderService _orders;

        public UserService(IProductService products, IOrderService orders)
        {
            _products = products;
            _orders = orders;
        }

        public IUser? CreateUser(string option)
        {
            return option switch
            {
                "1" => new RegularUser("Client", new RegularMenu(_products, _orders, Enumerable.Empty<IShippingCalculator>())),
                "2" => new AdminUser("Admin", new AdminMenu(_products)),
                _ => null
            };
        }
    }
}