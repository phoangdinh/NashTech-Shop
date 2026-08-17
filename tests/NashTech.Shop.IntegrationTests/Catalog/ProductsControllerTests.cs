using System.Net;
using FluentAssertions;

namespace NashTech.Shop.IntegrationTests.Catalog;

public sealed class ProductsControllerTests : IClassFixture<ShopWebApplicationFactory>
{
    private readonly ShopWebApplicationFactory _factory;

    public ProductsControllerTests(ShopWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    [Trait("Story", "US-001")]
    public async Task Index_WithSeededCatalogue_ListsProducts()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Products");
        var html = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        html.Should().Contain("NashBook Pro 14");
    }

    [Fact]
    [Trait("Story", "US-002")]
    public async Task Search_KeywordMatchesNothing_ReturnsEmptyResult()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Products/Search?keyword=zzzznotfound");
        var json = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        json.Should().Contain("\"totalCount\":0");
    }

    [Fact]
    [Trait("Story", "US-002")]
    public async Task Search_KeywordMatchesProduct_ReturnsOnlyMatches()
    {
        var client = _factory.CreateClient();

        var json = await client.GetStringAsync("/Products/Search?keyword=NashPhone");

        json.Should().Contain("NashPhone X").And.NotContain("NashBook Pro 14");
    }
}
