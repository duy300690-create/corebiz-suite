using CoreBiz.AquaStore.Web.Models;
using CoreBiz.AquaStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Web.Controllers;

public class ProductsController(IAquaCatalogService catalogService) : Controller
{
    public async Task<IActionResult> Index(
        string? keyword,
        string? category,
        string? species,
        string? stage,
        string? brand,
        string? priceRange,
        string sort = "newest")
    {
        var vm = await catalogService.GetCatalogAsync(
            keyword, category, species, stage, brand, priceRange, sort, HttpContext.RequestAborted);
        return View(vm);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var vm = await catalogService.GetProductDetailAsync(id, HttpContext.RequestAborted);
        return vm is null ? NotFound() : View(vm);
    }
}

