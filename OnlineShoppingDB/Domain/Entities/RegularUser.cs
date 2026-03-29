using OnlineShoppingDB.Presentation.Menus;

namespace OnlineShoppingDB.Domain.Entities
{
    public class RegularUser : IUser
    {
        public string Name { get; }

        private readonly RegularMenu _menu;

        public RegularUser(string name, RegularMenu menu)
        {
            Name = name;
            _menu = menu;
        }

        public Task ShowMenuAsync() => _menu.RunAsync();
    }
}