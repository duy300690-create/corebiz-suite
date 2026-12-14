using CoreBiz.AquaStore.Web.Models;
using CoreBiz.AquaStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Web.Controllers;

public class HomeController(AquaStoreClientService storeApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        var ct = HttpContext.RequestAborted;
        var products = await storeApi.GetProductsAsync(ct);
        var articles = await storeApi.GetArticlesAsync(ct);

        var vm = new HomeViewModel
        {
            AllProducts = products,
            BestSellers = products.Where(p => p.IsBestSeller).Take(8).ToList(),
            Articles = articles
        };

        return View(vm);
    }

    public IActionResult About() => View();

    public IActionResult Error() => View();
}

