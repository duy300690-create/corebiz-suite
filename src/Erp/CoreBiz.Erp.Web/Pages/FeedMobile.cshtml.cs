using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedMobileModel(FeedErpApiService feedApi, ILogger<FeedMobileModel> logger) : PageModel
{
    public List<FeedSalesOrderDto> PendingOrders { get; set; } = [];
    public List<PondDiaryAlertDto> PondAlerts { get; set; } = [];
    public List<FeedCustomerDto> Customers { get; set; } = [];
    public List<FeedSkuDto> Skus { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            var ct = HttpContext.RequestAborted;
            var dash = await feedApi.GetDashboardAsync(ct);
            PondAlerts = dash.PondAlerts;
            PendingOrders = (await feedApi.GetOrdersAsync(ct)).Where(o => o.Status == "Chờ duyệt vượt hạn mức").ToList();
            Customers = await feedApi.GetCustomersAsync(ct);
            Skus = await feedApi.GetSkusAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải dữ liệu phê duyệt di động.");
        }
    }

    public async Task<IActionResult> OnPostApproveAsync(string orderCode, bool approved, string note)
    {
        await feedApi.ApproveOrderAsync(orderCode, approved, note ?? "", HttpContext.RequestAborted);
        return new OkResult();
    }
}

