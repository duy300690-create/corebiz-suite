using CoreBiz.Public.Web.Models;
using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class IndexModel(PublicApiService publicApi) : PageModel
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
            ContactFeedback = "Vui lòng nhập Họ tên và Số điện thoại để nhận bảng giá.";
            return Page();
        }

        var sent = await publicApi.SubmitContactAsync(Inquiry, HttpContext.RequestAborted);
        ContactSubmitted = true;
        ContactFeedback = sent
            ? "Cảm ơn bạn! Yêu cầu báo giá đại lý đã được ghi nhận trên hệ thống Demo."
            : "Đã ghi nhận thông tin liên hệ mẫu tại giao diện.";

        Inquiry = new();
        return Page();
    }

    public async Task<IActionResult> OnPostContactAjaxAsync([FromBody] ContactInquiryDto? dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Phone))
        {
            return new JsonResult(new { ok = false, message = "Vui lòng nhập Họ tên và Số điện thoại." });
        }

        var sent = await publicApi.SubmitContactAsync(dto, HttpContext.RequestAborted);
        return new JsonResult(new
        {
            ok = true,
            message = sent
                ? "Cảm ơn bạn! Yêu cầu nhận báo giá đại lý đã được tiếp nhận."
                : "Đã ghi nhận thông tin liên hệ mẫu tại giao diện."
        });
    }

    private async Task LoadContentAsync()
    {
        var ct = HttpContext.RequestAborted;
        Profile = await publicApi.GetProfileAsync(ct);
        News = await publicApi.GetNewsArticlesAsync(ct);

        var allProducts = await publicApi.GetProductsAsync(ct);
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
                p.Summary.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        Products = filtered.ToList();
    }
}
