using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class IndexModel(PublicApiService publicApi) : PageModel
{
    public CompanyProfileDto Profile { get; set; } = new();
    public IReadOnlyList<FeaturedProductDto> Products { get; set; } = [];
    public IReadOnlyList<NewsPostDto> News { get; set; } = [];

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
            ContactFeedback = "Vui lòng nhập Họ tên và Số điện thoại để chúng tôi liên hệ lại.";
            return Page();
        }

        var sent = await publicApi.SubmitContactAsync(Inquiry);
        ContactSubmitted = true;
        ContactFeedback = sent
            ? "Cảm ơn bạn! Yêu cầu tư vấn đã được gửi tới CoreBiz. Bộ phận kỹ thuật sẽ phản hồi trong 2 giờ làm việc."
            : "Đã ghi nhận thông tin liên hệ của bạn (API quảng bá đang offline nên tạm xác nhận tại giao diện).";

        Inquiry = new();
        return Page();
    }

    private async Task LoadContentAsync()
    {
        Profile = await publicApi.GetProfileAsync();
        Products = await publicApi.GetProductsAsync();
        News = await publicApi.GetNewsAsync();
    }
}
