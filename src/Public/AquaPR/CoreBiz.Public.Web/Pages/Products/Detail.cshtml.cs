using CoreBiz.Public.Web.Models;
using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages.Products;

public class DetailModel(PublicApiService publicApi) : PageModel
{
    public ProductDetailViewModel? Item { get; set; }
    public List<FeaturedProductDto> RelatedProducts { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Code { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var all = await publicApi.GetProductsAsync();
        if (string.IsNullOrWhiteSpace(Code))
        {
            Item = await publicApi.GetProductByCodeAsync(all.FirstOrDefault()?.Code);
        }
        else
        {
            Item = await publicApi.GetProductByCodeAsync(Code);
        }

        if (Item is null)
        {
            return Page();
        }

        RelatedProducts = all
            .Where(p => !p.Code.Equals(Item.Product.Code, StringComparison.OrdinalIgnoreCase))
            .Take(3)
            .ToList();

        return Page();
    }
}
