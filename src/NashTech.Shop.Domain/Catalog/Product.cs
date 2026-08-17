using NashTech.Shop.Domain.Common;

namespace NashTech.Shop.Domain.Catalog;

public sealed class Product
{
    private Product()
    {
    }

    public Product(string name, string description, decimal price, int stock, int categoryId, string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name is required.");
        }

        if (price <= 0m)
        {
            throw new DomainException("Product price must be greater than zero.");
        }

        if (stock < 0)
        {
            throw new DomainException("Product stock cannot be negative.");
        }

        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
        ImageUrl = imageUrl;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string? ImageUrl { get; private set; }
    public int CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public bool IsInStock => Stock > 0;

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }

        if (quantity > Stock)
        {
            throw new DomainException($"Only {Stock} units of '{Name}' are available.");
        }

        Stock -= quantity;
    }
}
