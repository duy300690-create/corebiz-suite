using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedRebatesModel(FeedErpApiService feedApi, ILogger<FeedRebatesModel> logger) : PageModel
{
    public List<RebateProgressDto> Rebates { get; set; } = [];

    public async Task OnGetAsync()
    {
        try { Rebates = (await feedApi.GetDashboardAsync(HttpContext.RequestAborted)).BrandRebates; }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải dữ liệu chiết khấu hãng.");
        }
    }
}

