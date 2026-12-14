using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class ProductionModel(
    ProductionApiService productionService,
    AppLocalizer localizer,
    ILogger<ProductionModel> logger) : PageModel
{
    public List<ProductionOrderDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try { Items = await productionService.GetAllAsync(HttpContext.RequestAborted); }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách lệnh sản xuất.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveProductionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.ProductName))
            return BadRequest(localizer["Msg.RequiredProductName"]);

        if (request.IsEdit)
            await productionService.UpdateAsync(request.Data.OrderCode, request.Data, HttpContext.RequestAborted);
        else
            await productionService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string orderCode)
    {
        await productionService.DeleteAsync(orderCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await productionService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "Mã lệnh", "Sản phẩm", "Phân xưởng", "Kế hoạch", "Hoàn thành", "Ưu tiên", "Trạng thái" };
        var rows = items.Select(x => new[]
        {
            x.OrderCode, x.ProductName, x.Workshop,
            x.PlannedQuantity.ToString(), x.CompletedQuantity.ToString(),
            x.Priority, x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"lenh-san-xuat-{DateTime.Today:yyyyMMdd}.csv");
    }

    public class SaveProductionRequest
    {
        public bool IsEdit { get; set; }
        public ProductionOrderDto Data { get; set; } = new();
    }
}

