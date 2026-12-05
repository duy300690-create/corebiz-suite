using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class IndexModel(
    DashboardApiService dashboardService,
    InventoryApiService inventoryService,
    AuditLogApiService auditLogService,
    GlobalSearchApiService globalSearchService) : PageModel
{
    public DashboardSummaryDto Summary { get; set; } = new();
    public List<WarehouseStockDto> LowStocks { get; set; } = [];
    public List<AuditLogDto> RecentLogs { get; set; } = [];
    public bool ApiDisconnected { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Summary = await dashboardService.GetSummaryAsync() ?? new DashboardSummaryDto();
            var stocks = await inventoryService.GetStocksAsync();
            LowStocks = stocks.Where(s => s.QuantityOnHand <= s.MinStockLevel).ToList();
            RecentLogs = (await auditLogService.GetRecentAsync()).Take(6).ToList();
        }
        catch
        {
            ApiDisconnected = true;
            Summary = new DashboardSummaryDto
            {
                RevenueSeries =
                [
                    new() { MonthLabel = "T7", RevenueMillions = 380, ExpenseMillions = 250 },
                    new() { MonthLabel = "T8", RevenueMillions = 425, ExpenseMillions = 270 },
                    new() { MonthLabel = "T9", RevenueMillions = 410, ExpenseMillions = 260 },
                    new() { MonthLabel = "T10", RevenueMillions = 495, ExpenseMillions = 305 },
                    new() { MonthLabel = "T11", RevenueMillions = 560, ExpenseMillions = 335 },
                    new() { MonthLabel = "T12", RevenueMillions = 643, ExpenseMillions = 322 }
                ],
                RevenueByCategory =
                [
                    new() { CategoryName = "Cơ khí CNC", SharePercent = 44 },
                    new() { CategoryName = "Tủ điện & Vỏ máy", SharePercent = 31 },
                    new() { CategoryName = "Kết cấu thép", SharePercent = 17 },
                    new() { CategoryName = "Dịch vụ gia công", SharePercent = 8 }
                ]
            };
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

