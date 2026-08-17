using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NashTech.Shop.Infrastructure.Persistence;

namespace NashTech.Shop.IntegrationTests;

public sealed class ShopWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // EF Core 9 also registers IDbContextOptionsConfiguration<T>, which still carries the SQL Server provider.
            var descriptors = services
                .Where(d => d.ServiceType.FullName?.Contains(nameof(ShopDbContext), StringComparison.Ordinal) == true
                            || d.ServiceType == typeof(DbContextOptions)
                            || d.ServiceType == typeof(ShopDbContext))
                .ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ShopDbContext>(options => options.UseSqlite(_connection));
        });
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
        await db.Database.EnsureCreatedAsync();
        await ShopDbSeeder.SeedAsync(db);
    }

    public new async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await base.DisposeAsync();
    }
}
