using Microsoft.AspNetCore.Mvc;
using NashTech.Shop.Application.Catalog;
using NashTech.Shop.Web.Models;

namespace NashTech.Shop.Web.Controllers;

public sealed class ProductsController : Controller
{
    private readonly CatalogService _catalog;

    public ProductsController(CatalogService catalog)
    {
        _catalog = catalog;
    }

    // US-001, US-002: browse and search the catalogue.
    [HttpGet]
    public async Task<IActionResult> Index(string? keyword, int? categoryId, int page = 1, CancellationToken cancellationToken = default)
    {
        var products = await _catalog.BrowseAsync(keyword, categoryId, page, cancellationToken: cancellationToken);

        var model = new ProductListViewModel
        {
            Products = products,
            Keyword = keyword,
            CategoryId = categoryId
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? keyword, int? categoryId, int page = 1, CancellationToken cancellationToken = default)
    {
        var products = await _catalog.BrowseAsync(keyword, categoryId, page, cancellationToken: cancellationToken);
        return Json(products);
    }
}
