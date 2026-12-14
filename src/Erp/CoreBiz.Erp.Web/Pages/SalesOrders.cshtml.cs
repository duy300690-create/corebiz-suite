using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SalesOrdersModel(
    SalesOrderApiService salesOrderService,
    AppLocalizer localizer,
    ILogger<SalesOrdersModel> logger) : PageModel
{
    public List<SalesOrderDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try { Items = await salesOrderService.GetAllAsync(HttpContext.RequestAborted); }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách đơn bán hàng.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.CustomerName))
            return BadRequest(localizer["Msg.RequiredCustomerName"]);

        if (request.IsEdit)
            await salesOrderService.UpdateAsync(request.Data.OrderCode, request.Data, HttpContext.RequestAborted);
        else
            await salesOrderService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string orderCode)
    {
        await salesOrderService.DeleteAsync(orderCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await salesOrderService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "Mã đơn", "Khách hàng", "Sản phẩm", "Ngày giao", "Tổng tiền", "Thanh toán", "Trạng thái" };
        var rows = items.Select(x => new[]
        {
            x.OrderCode, x.CustomerName, x.ProductSummary,
            x.DeliveryDate?.ToString("yyyy-MM-dd") ?? "",
            x.TotalAmount.ToString("0"), x.PaymentStatus, x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"don-ban-hang-{DateTime.Today:yyyyMMdd}.csv");
    }

    public class SaveOrderRequest
    {
        public bool IsEdit { get; set; }
        public SalesOrderDto Data { get; set; } = new();
    }
}

