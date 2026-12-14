using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class ProductsModel(
    ProductApiService productService,
    AppLocalizer localizer,
    ILogger<ProductsModel> logger) : PageModel
{
    public List<ProductDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try
        {
            Items = await productService.GetAllAsync(HttpContext.RequestAborted);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách sản phẩm.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.Name))
            return BadRequest(localizer["Msg.RequiredProductName"]);

        if (request.IsEdit)
        {
            await productService.UpdateAsync(request.Data.Sku, request.Data, HttpContext.RequestAborted);
        }
        else
        {
            await productService.CreateAsync(request.Data, HttpContext.RequestAborted);
        }

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string sku)
    {
        await productService.DeleteAsync(sku, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await productService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "Sku", "Name", "Category", "Unit", "CostPrice", "SalePrice", "MinStockLevel", "IsActive", "Description" };
        var rows = items.Select(x => new[]
        {
            x.Sku, x.Name, x.Category, x.Unit,
            x.CostPrice.ToString("0"), x.SalePrice.ToString("0"),
            x.MinStockLevel.ToString(), x.IsActive ? "true" : "false", x.Description
        });
        var bytes = CsvHelper.BuildCsvBytes(headers, rows);
        return File(bytes, "text/csv; charset=utf-8", $"san-pham-{DateTime.Today:yyyyMMdd}.csv");
    }

    public IActionResult OnGetTemplateCsv()
    {
        var headers = new[] { "Sku", "Name", "Category", "Unit", "CostPrice", "SalePrice", "MinStockLevel", "IsActive", "Description" };
        var rows = new[]
        {
            new[] { "SP-NEW-001", "Trục thép tiện CNC", "Cơ khí chính xác", "Cái", "150000", "240000", "30", "true", "Gia công mẫu CSV" }
        };
        var bytes = CsvHelper.BuildCsvBytes(headers, rows);
        return File(bytes, "text/csv; charset=utf-8", "mau-import-san-pham.csv");
    }

    public async Task<IActionResult> OnPostImportCsvAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(localizer["Msg.RequiredCsvFile"]);

        using var reader = new StreamReader(file.OpenReadStream());
        var content = await reader.ReadToEndAsync();
        var rows = CsvHelper.ParseCsv(content);
        if (rows.Count <= 1)
            return BadRequest(localizer["Msg.EmptyCsvFile"]);

        var items = new List<ProductDto>();
        foreach (var row in rows.Skip(1))
        {
            if (row.Length < 2 || string.IsNullOrWhiteSpace(row[1])) continue;
            items.Add(new ProductDto
            {
                Sku = row[0],
                Name = row[1],
                Category = row.Length > 2 && !string.IsNullOrWhiteSpace(row[2]) ? row[2] : "Cơ khí chính xác",
                Unit = row.Length > 3 && !string.IsNullOrWhiteSpace(row[3]) ? row[3] : "Cái",
                CostPrice = row.Length > 4 && decimal.TryParse(row[4], out var cost) ? cost : 0,
                SalePrice = row.Length > 5 && decimal.TryParse(row[5], out var sale) ? sale : 0,
                MinStockLevel = row.Length > 6 && int.TryParse(row[6], out var min) ? min : 20,
                IsActive = row.Length <= 7 || !bool.TryParse(row[7], out var active) || active,
                Description = row.Length > 8 ? row[8] : string.Empty
            });
        }

        var count = await productService.ImportAsync(items, HttpContext.RequestAborted);
        return new JsonResult(new { count });
    }

    public class SaveProductRequest
    {
        public bool IsEdit { get; set; }
        public ProductDto Data { get; set; } = new();
    }
}

