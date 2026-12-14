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
        var ct = HttpContext.RequestAborted;
        var all = await publicApi.GetProductsAsync(ct);
        if (string.IsNullOrWhiteSpace(Code))
        {
            Item = await publicApi.GetProductByCodeAsync(all.FirstOrDefault()?.Code, ct);
        }
        else
        {
            Item = await publicApi.GetProductByCodeAsync(Code, ct);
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
