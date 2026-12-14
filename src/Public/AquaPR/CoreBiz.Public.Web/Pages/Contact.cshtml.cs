using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class ContactModel(PublicApiService publicApi) : PageModel
{
    public CompanyProfileDto Profile { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? QuoteSku { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? QuoteName { get; set; }

    [BindProperty]
    public ContactInquiryDto Inquiry { get; set; } = new();

    public bool ContactSubmitted { get; set; }
    public string? ContactFeedback { get; set; }

    public async Task OnGetAsync()
    {
        Profile = await publicApi.GetProfileAsync(HttpContext.RequestAborted);

        if (!string.IsNullOrWhiteSpace(QuoteSku))
        {
            var label = string.IsNullOrWhiteSpace(QuoteName) ? QuoteSku : $"[{QuoteSku}] {QuoteName}";
            Inquiry.Message = $"Tôi cần nhận báo giá đại lý cho sản phẩm: {label} — ";
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Profile = await publicApi.GetProfileAsync(HttpContext.RequestAborted);

        if (string.IsNullOrWhiteSpace(Inquiry.FullName) || string.IsNullOrWhiteSpace(Inquiry.Phone))
        {
            ContactFeedback = "Vui lòng nhập Họ tên và Số điện thoại để nhận báo giá.";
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
}
