using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedOrdersModel(FeedErpApiService feedApi) : PageModel
{
    public List<FeedSalesOrderDto> Orders { get; set; } = [];
    public List<FeedSkuDto> Skus { get; set; } = [];
    public List<FeedCustomerDto> Customers { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            Orders = await feedApi.GetOrdersAsync();
            Skus = await feedApi.GetSkusAsync();
            Customers = await feedApi.GetCustomersAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostCreateOrderAsync([FromBody] FeedSalesOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerCode) || dto.Lines.Count == 0)
            return BadRequest("Vui lòng chọn Khách hàng và ít nhất 1 mặt hàng.");
        var created = await feedApi.CreateOrderAsync(dto);
        return new JsonResult(created);
    }

    public async Task<IActionResult> OnPostUpdateOrderAsync([FromBody] FeedSalesOrderDto dto)
    {
        await feedApi.UpdateOrderAsync(dto.OrderCode, dto);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteOrderAsync(string orderCode)
    {
        await feedApi.DeleteOrderAsync(orderCode);
        return new OkResult();
    }
}
