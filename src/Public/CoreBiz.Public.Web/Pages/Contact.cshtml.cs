using CoreBiz.Public.Web.Helpers;
using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class ContactModel(PublicApiService publicApi, AppLocalizer localizer) : PageModel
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
        Profile = await publicApi.GetProfileAsync();

        if (!string.IsNullOrWhiteSpace(QuoteSku))
        {
            var prefix = localizer["Js.QuotePromptPrefix"];
            var label = string.IsNullOrWhiteSpace(QuoteName) ? QuoteSku : $"[{QuoteSku}] {QuoteName}";
            Inquiry.Message = $"{prefix}: {label} — ";
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Profile = await publicApi.GetProfileAsync();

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
}
