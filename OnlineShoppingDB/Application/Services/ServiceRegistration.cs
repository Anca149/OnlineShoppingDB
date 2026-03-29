using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineShoppingDB.Infrastructure.Persistence;
using OnlineShoppingDB.Infrastructure.Repositories;
using OnlineShoppingDB.Presentation.Menus;

namespace OnlineShoppingDB.Application.Services
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<OnlineShoppingDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IProductRepository, EfProductRepository>();
            services.AddScoped<IOrderRepository, EfOrderRepository>();

            services.AddScoped<IUnitOfWork, EfUnitOfWork>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IProductService, ProductService>();

            services.AddScoped(sp => new AdminMenu(sp.GetRequiredService<IProductService>()));
            services.AddScoped<RegularMenu>();

            services.AddScoped<IShippingCalculator, ShippingCargus>();
            services.AddScoped<IShippingCalculator, SamedayShipping>();
            services.AddScoped<IShippingCalculator, FanCourierShipping>();

            return services;
        }
    }
}