using CoreBiz.Public.Web.Helpers;
using CoreBiz.Public.Web.Models;
using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class IndexModel(PublicApiService publicApi, AppLocalizer localizer) : PageModel
{
    public CompanyProfileDto Profile { get; set; } = new();
    public List<FeaturedProductDto> Products { get; set; } = [];
    public List<string> Categories { get; set; } = [];
    public IReadOnlyList<NewsArticleViewModel> News { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    [BindProperty]
    public ContactInquiryDto Inquiry { get; set; } = new();

    public bool ContactSubmitted { get; set; }
    public string? ContactFeedback { get; set; }

    public async Task OnGetAsync()
    {
        await LoadContentAsync();
    }

    public async Task<IActionResult> OnPostContactAsync()
    {
        await LoadContentAsync();

        if (string.IsNullOrWhiteSpace(Inquiry.FullName) || string.IsNullOrWhiteSpace(Inquiry.Phone))
        {
            ContactFeedback = localizer["Contact.RequiredError"];
            return Page();
        }

        var sent = await publicApi.SubmitContactAsync(Inquiry);
        ContactSubmitted = true;
        ContactFeedback = sent
            ? localizer["Contact.SuccessApi"]
            : localizer["Contact.SuccessFallback"];

        Inquiry = new();
        return Page();
    }

    public async Task<IActionResult> OnPostContactAjaxAsync([FromBody] ContactInquiryDto? dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Phone))
        {
            return new JsonResult(new
            {
                ok = false,
                message = localizer["Contact.RequiredError"]
            });
        }

        var sent = await publicApi.SubmitContactAsync(dto);
        return new JsonResult(new
        {
            ok = true,
            message = sent
                ? localizer["Contact.SuccessApi"]
                : localizer["Contact.SuccessFallback"]
        });
    }

    public IActionResult OnGetSetLanguage(string culture, string returnUrl = "/")
    {
        var validCulture = culture is "en" or "zh" ? culture : "vi";
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(validCulture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true });

        var safeReturn = string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/" : returnUrl;
        return LocalRedirect(safeReturn);
    }

    private async Task LoadContentAsync()
    {
        Profile = await publicApi.GetProfileAsync();
        News = await publicApi.GetNewsArticlesAsync();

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
            filtered = filtered
                .Where(p =>
                    p.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    p.Summary.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    localizer.Map(p.Name).Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    localizer.Map(p.Summary).Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.Code.Equals(keyword, StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(p => p.Code.StartsWith(keyword, StringComparison.OrdinalIgnoreCase));
        }

        Products = filtered.ToList();
    }
}
