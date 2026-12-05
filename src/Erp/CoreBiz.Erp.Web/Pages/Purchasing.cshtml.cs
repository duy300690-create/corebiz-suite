using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class PurchasingModel(PurchasingApiService purchasingService, AppLocalizer localizer) : PageModel
{
    public List<SupplierDto> Suppliers { get; set; } = [];
    public List<PurchaseOrderDto> Orders { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try
        {
            Suppliers = await purchasingService.GetSuppliersAsync();
            Orders = await purchasingService.GetOrdersAsync();
        }
        catch
        {
            Suppliers = [];
            Orders = [];
        }
    }

    public async Task<IActionResult> OnPostSavePoAsync([FromBody] SavePoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.MaterialSummary))
            return BadRequest(localizer["Msg.RequiredMaterial"]);

        if (request.IsEdit)
            await purchasingService.UpdateOrderAsync(request.Data.PoCode, request.Data);
        else
            await purchasingService.CreateOrderAsync(request.Data);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeletePoAsync(string poCode)
    {
        await purchasingService.DeleteOrderAsync(poCode);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostSaveSupplierAsync([FromBody] SaveSupplierRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.Name))
            return BadRequest(localizer["Msg.RequiredSupplierName"]);

        if (request.IsEdit)
            await purchasingService.UpdateSupplierAsync(request.Data.SupplierCode, request.Data);
        else
            await purchasingService.CreateSupplierAsync(request.Data);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteSupplierAsync(string supplierCode)
    {
        await purchasingService.DeleteSupplierAsync(supplierCode);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportOrdersCsvAsync()
    {
        var orders = await purchasingService.GetOrdersAsync();
        var headers = new[] { "Mã PO", "Nhà cung cấp", "Vật tư", "Ngày dự kiến", "Tổng tiền", "Trạng thái" };
        var rows = orders.Select(x => new[]
        {
            x.PoCode, x.SupplierName, x.MaterialSummary,
            x.ExpectedDate?.ToString("yyyy-MM-dd") ?? "",
            x.TotalAmount.ToString("0"), x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"don-mua-hang-{DateTime.Today:yyyyMMdd}.csv");
    }

    public class SavePoRequest
    {
        public bool IsEdit { get; set; }
        public PurchaseOrderDto Data { get; set; } = new();
    }

    public class SaveSupplierRequest
    {
        public bool IsEdit { get; set; }
        public SupplierDto Data { get; set; } = new();
    }
}

