using NashTech.Shop.Application.Catalog;

namespace NashTech.Shop.Web.Models;

public sealed class ProductListViewModel
{
    public required PagedResult<ProductListItemDto> Products { get; init; }
    public string? Keyword { get; init; }
    public int? CategoryId { get; init; }
}
