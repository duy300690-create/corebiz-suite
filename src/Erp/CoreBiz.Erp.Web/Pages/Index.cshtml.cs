using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class IndexModel(
    FeedErpApiService feedApi,
    AuditLogApiService auditLogService,
    GlobalSearchApiService globalSearchService) : PageModel
{
    public FeedDashboardDto Dash { get; set; } = new();
    public List<AuditLogDto> RecentLogs { get; set; } = [];
    public bool ApiDisconnected { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Dash = await feedApi.GetDashboardAsync();
            RecentLogs = (await auditLogService.GetRecentAsync()).Take(5).ToList();
        }
        catch
        {
            ApiDisconnected = true;
        }
    }

    public async Task<IActionResult> OnGetGlobalSearchAsync(string code)
    {
        try
        {
            var results = await globalSearchService.SearchByCodeAsync(code);
            return new JsonResult(results);
        }
        catch
        {
            return new JsonResult(Array.Empty<GlobalCodeSearchResultDto>());
        }
    }

    public IActionResult OnGetSetLanguage(string culture, string returnUrl = "/")
    {
        var validCulture = culture is "en" or "zh" ? culture : "vi";
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(validCulture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true });

        return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl);
    }
}
