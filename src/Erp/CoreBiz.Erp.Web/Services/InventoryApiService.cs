using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class InventoryApiService(HttpClient httpClient)
{
    public async Task<List<WarehouseStockDto>> GetStocksAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<WarehouseStockDto>>("api/inventory/stocks");
        return items ?? [];
    }

    public async Task<List<StockTransactionDto>> GetTransactionsAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<StockTransactionDto>>("api/inventory/transactions");
        return items ?? [];
    }

    public async Task<StockTransactionDto?> CreateTransactionAsync(StockTransactionDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/inventory/transactions", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StockTransactionDto>();
    }

    public async Task<StockTransactionDto?> UpdateTransactionAsync(string transactionCode, StockTransactionDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/inventory/transactions/{Uri.EscapeDataString(transactionCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StockTransactionDto>();
    }

    public async Task DeleteTransactionAsync(string transactionCode)
    {
        var response = await httpClient.DeleteAsync($"api/inventory/transactions/{Uri.EscapeDataString(transactionCode)}");
        response.EnsureSuccessStatusCode();
    }
}

