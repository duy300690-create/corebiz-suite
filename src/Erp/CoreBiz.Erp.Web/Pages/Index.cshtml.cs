using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class IndexModel(
    FeedErpApiService feedApi,
    GlobalSearchApiService globalSearchService) : PageModel
{
    public FeedDashboardDto Dash { get; set; } = new();
    public bool ApiDisconnected { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Dash = await feedApi.GetDashboardAsync();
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

    public async Task<IActionResult> OnPostResetDataAsync()
    {
        await feedApi.ResetDataAsync();
        return new JsonResult(new { success = true });
    }
}
