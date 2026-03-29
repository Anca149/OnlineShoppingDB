using OnlineShoppingDB.Presentation.Menus;

namespace OnlineShoppingDB.Domain.Entities
{
    public class AdminUser : IUser
    {
        public string Name { get; }

        private readonly AdminMenu _menu;

        public AdminUser(string name, AdminMenu menu)
        {
            Name = name;
            _menu = menu;
        }

        public Task ShowMenuAsync() => _menu.RunAsync();
    }
}