namespace NashTech.Shop.Application.Catalog;

public sealed class CatalogService
{
    public const int DefaultPageSize = 12;
    private const int MaxPageSize = 48;

    private readonly IProductQueries _productQueries;

    public CatalogService(IProductQueries productQueries)
    {
        _productQueries = productQueries;
    }

    public Task<PagedResult<ProductListItemDto>> BrowseAsync(
        string? keyword,
        int? categoryId,
        int page,
        int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = page < 1 ? 1 : page;
        var safePageSize = pageSize is < 1 or > MaxPageSize ? DefaultPageSize : pageSize;

        return _productQueries.SearchAsync(
            string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
            categoryId,
            safePage,
            safePageSize,
            cancellationToken);
    }
}
