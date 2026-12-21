using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedOrdersModel(FeedErpApiService feedApi, ILogger<FeedOrdersModel> logger) : PageModel
{
    public List<FeedSalesOrderDto> Orders { get; set; } = [];
    public List<FeedSkuDto> Skus { get; set; } = [];
    public List<FeedCustomerDto> Customers { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            var ct = HttpContext.RequestAborted;
            Orders = await feedApi.GetOrdersAsync(ct);
            Skus = await feedApi.GetSkusAsync(ct);
            Customers = await feedApi.GetCustomersAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách đơn bán hàng thức ăn.");
        }
    }

    public async Task<IActionResult> OnPostCreateOrderAsync([FromBody] FeedSalesOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerCode) || dto.Lines.Count == 0)
            return BadRequest("Vui lòng chọn Khách hàng và ít nhất 1 mặt hàng.");
        var created = await feedApi.CreateOrderAsync(dto, HttpContext.RequestAborted);
        return new JsonResult(created);
    }

    public async Task<IActionResult> OnPostUpdateOrderAsync([FromBody] FeedSalesOrderDto dto)
    {
        await feedApi.UpdateOrderAsync(dto.OrderCode, dto, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteOrderAsync(string orderCode)
    {
        var kq = await feedApi.DeleteOrderAsync(orderCode, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }
}
