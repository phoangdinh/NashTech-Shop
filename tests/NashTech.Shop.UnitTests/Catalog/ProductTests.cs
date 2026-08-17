using FluentAssertions;
using NashTech.Shop.Domain.Catalog;
using NashTech.Shop.Domain.Common;

namespace NashTech.Shop.UnitTests.Catalog;

public sealed class ProductTests
{
    [Fact]
    [Trait("Story", "US-003")]
    public void Constructor_PriceIsZero_ThrowsDomainException()
    {
        var act = () => new Product("Widget", "desc", 0m, 5, 1);

        act.Should().Throw<DomainException>().WithMessage("*price*");
    }

    [Fact]
    [Trait("Story", "US-003")]
    public void IsInStock_StockIsZero_ReturnsFalse()
    {
        var product = new Product("Widget", "desc", 10m, 0, 1);

        product.IsInStock.Should().BeFalse();
    }

    [Fact]
    [Trait("Story", "US-007")]
    public void DecreaseStock_QuantityAvailable_ReducesStock()
    {
        var product = new Product("Widget", "desc", 10m, 5, 1);

        product.DecreaseStock(2);

        product.Stock.Should().Be(3);
    }

    [Fact]
    [Trait("Story", "US-007")]
    public void DecreaseStock_QuantityExceedsStock_ThrowsDomainException()
    {
        var product = new Product("Widget", "desc", 10m, 1, 1);

        var act = () => product.DecreaseStock(2);

        act.Should().Throw<DomainException>().WithMessage("*available*");
    }
}
