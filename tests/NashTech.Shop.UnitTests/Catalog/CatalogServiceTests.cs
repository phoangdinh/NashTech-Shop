using FluentAssertions;
using Moq;
using NashTech.Shop.Application.Catalog;

namespace NashTech.Shop.UnitTests.Catalog;

public sealed class CatalogServiceTests
{
    private readonly Mock<IProductQueries> _queries = new();

    [Theory]
    [Trait("Story", "US-001")]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(3, 3)]
    public async Task BrowseAsync_PageBelowOne_IsClampedToFirstPage(int requestedPage, int expectedPage)
    {
        SetupEmptyResult();

        await _catalogService().BrowseAsync(null, null, requestedPage);

        _queries.Verify(q => q.SearchAsync(null, null, expectedPage, CatalogService.DefaultPageSize, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Story", "US-002")]
    public async Task BrowseAsync_KeywordIsWhitespace_SearchesWithoutKeyword()
    {
        SetupEmptyResult();

        await _catalogService().BrowseAsync("   ", null, 1);

        _queries.Verify(q => q.SearchAsync(null, null, 1, CatalogService.DefaultPageSize, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Story", "US-002")]
    public async Task BrowseAsync_KeywordHasPadding_IsTrimmed()
    {
        SetupEmptyResult();

        await _catalogService().BrowseAsync("  laptop  ", null, 1);

        _queries.Verify(q => q.SearchAsync("laptop", null, 1, CatalogService.DefaultPageSize, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Story", "US-001")]
    public async Task BrowseAsync_PageSizeExceedsMaximum_FallsBackToDefault()
    {
        SetupEmptyResult();

        await _catalogService().BrowseAsync(null, null, 1, pageSize: 500);

        _queries.Verify(q => q.SearchAsync(null, null, 1, CatalogService.DefaultPageSize, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Story", "US-001")]
    public async Task BrowseAsync_ReturnsPagedResultFromQueries()
    {
        var expected = new PagedResult<ProductListItemDto>(
            [new ProductListItemDto(1, "NashBook Pro 14", 1899.00m, null, true)], 1, 12, 1);

        _queries.Setup(q => q.SearchAsync(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await _catalogService().BrowseAsync(null, null, 1);

        result.Should().BeSameAs(expected);
        result.TotalPages.Should().Be(1);
    }

    private CatalogService _catalogService() => new(_queries.Object);

    private void SetupEmptyResult() =>
        _queries.Setup(q => q.SearchAsync(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<ProductListItemDto>([], 1, 12, 0));
}
