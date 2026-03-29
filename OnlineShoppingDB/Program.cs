using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineShoppingDB.Application.Services;
using System.Linq;
using OnlineShoppingDB.Domain.Entities;
using OnlineShoppingDB.Infrastructure.Persistence;
using OnlineShoppingDB.Infrastructure.Repositories;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=OnlineShoppingDB;Trusted_Connection=True;";
        services.AddApplicationServices(connectionString);

        var provider = services.BuildServiceProvider();

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OnlineShoppingDbContext>();
            await DatabaseInitializer.InitializeAsync(db);

            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

        while (true)
        {
            Console.WriteLine("\n=== Online Shopping ===");
            Console.WriteLine("1. Utilizator");
            Console.WriteLine("2. Administrator");
            Console.WriteLine("0. Iesire");

            var choice = Console.ReadLine();

            if (choice == "0")
                break;

            switch (choice)
            {
                case "1":
                    {
                        var regularMenu = scope.ServiceProvider.GetRequiredService<OnlineShoppingDB.Presentation.Menus.RegularMenu>();
                        await regularMenu.RunAsync();
                        break;
                    }
                case "2":
                    {
                        var adminMenu = scope.ServiceProvider.GetRequiredService<OnlineShoppingDB.Presentation.Menus.AdminMenu>();
                        await adminMenu.RunAsync();
                        break;
                    }
                default:
                    Console.WriteLine("Optiune invalida.");
                    break;
            }
        }
        }
    }
}
