using Microsoft.EntityFrameworkCore;
using NashTech.Shop.Application.Catalog;

namespace NashTech.Shop.Infrastructure.Persistence;

public sealed class ProductQueries : IProductQueries
{
    private readonly ShopDbContext _db;

    public ProductQueries(ShopDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<ProductListItemDto>> SearchAsync(
        string? keyword,
        int? categoryId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.Products.AsNoTracking();

        if (categoryId is int id)
        {
            query = query.Where(p => p.CategoryId == id);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(p => EF.Functions.Like(p.Name, $"%{keyword}%")
                                     || EF.Functions.Like(p.Description, $"%{keyword}%"));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductListItemDto(p.Id, p.Name, p.Price, p.ImageUrl, p.Stock > 0))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductListItemDto>(items, page, pageSize, totalCount);
    }
}
