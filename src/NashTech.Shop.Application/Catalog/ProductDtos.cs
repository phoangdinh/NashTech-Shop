namespace NashTech.Shop.Application.Catalog;

public sealed record ProductListItemDto(int Id, string Name, decimal Price, string? ImageUrl, bool IsInStock);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
