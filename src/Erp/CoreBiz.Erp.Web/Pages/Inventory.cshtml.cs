using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class InventoryModel(InventoryApiService inventoryService, ProductApiService productService, AppLocalizer localizer) : PageModel
{
    public List<WarehouseStockDto> Stocks { get; set; } = [];
    public List<StockTransactionDto> Transactions { get; set; } = [];
    public List<ProductDto> Products { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            Stocks = await inventoryService.GetStocksAsync();
            Transactions = await inventoryService.GetTransactionsAsync();
            Products = await productService.GetAllAsync();
        }
        catch
        {
            Stocks = [];
            Transactions = [];
            Products = [];
        }
    }

    public async Task<IActionResult> OnPostSaveTransactionAsync([FromBody] SaveTransactionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.Sku))
            return BadRequest(localizer["Msg.RequiredSku"]);

        if (request.IsEdit)
        {
            await inventoryService.UpdateTransactionAsync(request.Data.TransactionCode, request.Data);
        }
        else
        {
            await inventoryService.CreateTransactionAsync(request.Data);
        }

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteTransactionAsync(string transactionCode)
    {
        await inventoryService.DeleteTransactionAsync(transactionCode);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportStocksCsvAsync()
    {
        var stocks = await inventoryService.GetStocksAsync();
        var headers = new[] { "Kho hàng", "Mã SKU", "Tên sản phẩm", "ĐVT", "Tồn thực tế", "Định mức tối thiểu" };
        var rows = stocks.Select(x => new[]
        {
            x.WarehouseName, x.Sku, x.ProductName, x.Unit,
            x.QuantityOnHand.ToString(), x.MinStockLevel.ToString()
        });
        var bytes = CsvHelper.BuildCsvBytes(headers, rows);
        return File(bytes, "text/csv; charset=utf-8", $"ton-kho-{DateTime.Today:yyyyMMdd}.csv");
    }

    public class SaveTransactionRequest
    {
        public bool IsEdit { get; set; }
        public StockTransactionDto Data { get; set; } = new();
    }
}

