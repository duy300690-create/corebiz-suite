using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedRebatesModel(FeedErpApiService feedApi) : PageModel
{
    public List<RebateProgressDto> Rebates { get; set; } = [];

    public async Task OnGetAsync()
    {
        try { Rebates = (await feedApi.GetDashboardAsync()).BrandRebates; }
        catch { }
    }
}

