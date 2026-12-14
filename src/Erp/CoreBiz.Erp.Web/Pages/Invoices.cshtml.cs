using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class InvoicesModel(
    InvoiceApiService invoiceService,
    SalesOrderApiService salesOrderService,
    ProductApiService productService,
    AppLocalizer localizer,
    ILogger<InvoicesModel> logger) : PageModel
{
    public List<InvoiceDto> Items { get; set; } = [];
    public List<SalesOrderDto> SalesOrders { get; set; } = [];
    public List<ProductDto> Products { get; set; } = [];

    public string? QueryCode { get; set; }
    public string? FromOrderCode { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public decimal TotalSub => Items.Sum(x => x.SubTotal);
    public decimal TotalVat => Items.Sum(x => x.VatAmount);
    public decimal TotalGrand => Items.Sum(x => x.TotalAmount);

    public async Task OnGetAsync(string? code, string? fromOrder, DateTime? fromDate, DateTime? toDate)
    {
        QueryCode = code;
        FromOrderCode = fromOrder;
        FromDate = fromDate;
        ToDate = toDate;

        try
        {
            var ct = HttpContext.RequestAborted;
            Items = await invoiceService.GetAllAsync(fromDate, toDate, ct);
            SalesOrders = await salesOrderService.GetAllAsync(ct);
            Products = await productService.GetAllAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải dữ liệu hóa đơn.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveInvoiceRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.CustomerName))
            return BadRequest(localizer["Msg.RequiredCustomerName"]);

        if (request.IsEdit)
            await invoiceService.UpdateAsync(request.Data.InvoiceCode, request.Data, HttpContext.RequestAborted);
        else
            await invoiceService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string invoiceCode)
    {
        await invoiceService.DeleteAsync(invoiceCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportDailyCsvAsync(DateTime? fromDate, DateTime? toDate)
    {
        var items = await invoiceService.GetAllAsync(fromDate, toDate, HttpContext.RequestAborted);
        var headers = new[] { "Số HĐ", "Ngày xuất", "Mã ĐH", "Khách hàng", "MST", "Trước thuế", "VAT (%)", "Tiền VAT", "Tổng cộng", "Trạng thái" };
        var rows = items.Select(x => new[]
        {
            x.InvoiceCode, x.InvoiceDate?.ToString("yyyy-MM-dd") ?? "",
            x.OrderCode, x.CustomerName, x.CustomerTaxCode,
            x.SubTotal.ToString("0"), x.VatPercent.ToString("0"), x.VatAmount.ToString("0"),
            x.TotalAmount.ToString("0"), x.Status
        });
        var suffix = fromDate?.ToString("yyyyMMdd") ?? DateTime.Today.ToString("yyyyMMdd");
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"hoa-don-{suffix}.csv");
    }

    public class SaveInvoiceRequest
    {
        public bool IsEdit { get; set; }
        public InvoiceDto Data { get; set; } = new();
    }
}

