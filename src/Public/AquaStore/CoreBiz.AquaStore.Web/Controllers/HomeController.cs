using CoreBiz.AquaStore.Web.Models;
using CoreBiz.AquaStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Web.Controllers;

public class HomeController(AquaStoreClientService storeApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await storeApi.GetProductsAsync();
        var articles = await storeApi.GetArticlesAsync();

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

