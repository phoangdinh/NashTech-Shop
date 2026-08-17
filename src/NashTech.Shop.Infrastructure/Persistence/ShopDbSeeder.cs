using Microsoft.EntityFrameworkCore;
using NashTech.Shop.Domain.Catalog;

namespace NashTech.Shop.Infrastructure.Persistence;

public static class ShopDbSeeder
{
    public static async Task SeedAsync(ShopDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var laptops = new Category("Laptops", "laptops");
        var phones = new Category("Phones", "phones");
        db.Categories.AddRange(laptops, phones);
        await db.SaveChangesAsync(cancellationToken);

        db.Products.AddRange(
            new Product("NashBook Pro 14", "14-inch developer laptop with 32 GB RAM.", 1899.00m, 12, laptops.Id),
            new Product("NashBook Air 13", "Lightweight ultrabook for everyday work.", 1099.00m, 25, laptops.Id),
            new Product("NashPhone X", "Flagship phone with 120 Hz display.", 899.00m, 40, phones.Id),
            new Product("NashPhone Lite", "Budget phone with two-day battery.", 349.00m, 0, phones.Id));

        await db.SaveChangesAsync(cancellationToken);
    }
}
