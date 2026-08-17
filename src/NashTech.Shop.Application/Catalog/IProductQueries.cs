namespace NashTech.Shop.Application.Catalog;

public interface IProductQueries
{
    Task<PagedResult<ProductListItemDto>> SearchAsync(
        string? keyword,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
