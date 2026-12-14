using CoreBiz.Public.Web.Models;
using CoreBiz.Public.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages.News;

public class IndexModel(PublicApiService publicApi) : PageModel
{
    public IReadOnlyList<NewsArticleViewModel> Articles { get; set; } = [];
    public List<string> Categories { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        var all = await publicApi.GetNewsArticlesAsync(HttpContext.RequestAborted);
        Categories = all
            .Select(a => a.Post.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .ToList();

        Articles = string.IsNullOrWhiteSpace(Category) || Category == "All"
            ? all
            : all.Where(a => a.Post.Category.Equals(Category, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
