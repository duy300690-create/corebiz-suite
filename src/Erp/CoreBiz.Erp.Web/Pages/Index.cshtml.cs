using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class IndexModel(
    FeedErpApiService feedApi,
    GlobalSearchApiService globalSearchService,
    ILogger<IndexModel> logger) : PageModel
{
    public FeedDashboardDto Dash { get; set; } = new();
    public bool ApiDisconnected { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Dash = await feedApi.GetDashboardAsync(HttpContext.RequestAborted);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể kết nối ERP API để tải Dashboard.");
            ApiDisconnected = true;
        }
    }

    public async Task<IActionResult> OnGetGlobalSearchAsync(string code)
    {
        try
        {
            var results = await globalSearchService.SearchByCodeAsync(code, HttpContext.RequestAborted);
            return new JsonResult(results);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Lỗi tìm kiếm toàn hệ thống với mã {Code}.", code);
            return new JsonResult(Array.Empty<GlobalCodeSearchResultDto>());
        }
    }

    public async Task<IActionResult> OnPostResetDataAsync()
    {
        await feedApi.ResetDataAsync(HttpContext.RequestAborted);
        return new JsonResult(new { success = true });
    }
}
