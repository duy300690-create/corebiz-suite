using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class TradeDossiersModel(
    TradeDossierApiService dossierService,
    ProductApiService productService,
    CustomerApiService customerService,
    PurchasingApiService purchasingService,
    AppLocalizer localizer,
    ILogger<TradeDossiersModel> logger) : PageModel
{
    public List<TradeDossierDto> Items { get; set; } = [];
    public List<ProductDto> Products { get; set; } = [];
    public List<CustomerDto> Customers { get; set; } = [];
    public List<SupplierDto> Suppliers { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try
        {
            var ct = HttpContext.RequestAborted;
            Items = await dossierService.GetAllAsync(ct);
            Products = await productService.GetAllAsync(ct);
            Customers = await customerService.GetAllAsync(ct);
            Suppliers = await purchasingService.GetSuppliersAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách hồ sơ mua bán.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveDossierRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.Title) || string.IsNullOrWhiteSpace(request.Data.PartnerName))
            return BadRequest(localizer["Msg.RequiredDossier"]);

        if (request.IsEdit)
            await dossierService.UpdateAsync(request.Data.DossierCode, request.Data, HttpContext.RequestAborted);
        else
            await dossierService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string dossierCode)
    {
        await dossierService.DeleteAsync(dossierCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await dossierService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "Mã HS", "Loại", "Tiêu đề", "Đối tác", "Ngày lập", "Tạm tính", "VAT", "Tổng cộng", "Trạng thái" };
        var rows = items.Select(x => new[]
        {
            x.DossierCode, x.DossierType, x.Title, x.PartnerName,
            x.CreatedDate?.ToString("yyyy-MM-dd") ?? "",
            x.SubTotal.ToString("0"), x.VatAmount.ToString("0"), x.GrandTotal.ToString("0"), x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"ho-so-mua-ban-{DateTime.Today:yyyyMMdd}.csv");
    }

    public class SaveDossierRequest
    {
        public bool IsEdit { get; set; }
        public TradeDossierDto Data { get; set; } = new();
    }
}

