using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NashTech.Shop.Application.Catalog;
using NashTech.Shop.Infrastructure.Persistence;

namespace NashTech.Shop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddShopInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ShopDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("ShopDb")));

        services.AddScoped<IProductQueries, ProductQueries>();
        services.AddScoped<CatalogService>();

        return services;
    }
}
