using CoreBiz.Public.Web.Helpers;
using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages.Products;

public class IndexModel(PublicApiService publicApi, AppLocalizer localizer) : PageModel
{
    public List<FeaturedProductDto> Products { get; set; } = [];
    public List<string> Categories { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        var allProducts = await publicApi.GetProductsAsync();
        Categories = allProducts
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        IEnumerable<FeaturedProductDto> filtered = allProducts;

        if (!string.IsNullOrWhiteSpace(Category) && Category != "Tất cả")
        {
            filtered = filtered.Where(p => p.Category.Equals(Category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var keyword = Search.Trim();
            filtered = filtered.Where(p =>
                p.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                p.Summary.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                localizer.Map(p.Name).Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                localizer.Map(p.Summary).Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        Products = filtered.ToList();
    }
}
