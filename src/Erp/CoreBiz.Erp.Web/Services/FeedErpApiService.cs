using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class FeedErpApiService(HttpClient httpClient)
{
    public async Task<FeedDashboardDto> GetDashboardAsync()
        => await httpClient.GetFromJsonAsync<FeedDashboardDto>("api/feed/dashboard") ?? new();

    public async Task<PeriodLockStatusDto?> TogglePeriodLockAsync(string actor)
    {
        var res = await httpClient.PostAsync($"api/feed/period-lock/toggle?actor={Uri.EscapeDataString(actor)}", null);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<PeriodLockStatusDto>();
    }

    public async Task<List<FeedSkuDto>> GetSkusAsync()
        => await httpClient.GetFromJsonAsync<List<FeedSkuDto>>("api/feed/skus") ?? [];

    public async Task<FeedSkuDto?> CreateSkuAsync(FeedSkuDto dto)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/skus", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<FeedSkuDto>();
    }

    public async Task UpdateSkuAsync(string sku, FeedSkuDto dto)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/skus/{Uri.EscapeDataString(sku)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteSkuAsync(string sku)
    {
        var res = await httpClient.DeleteAsync($"api/feed/skus/{Uri.EscapeDataString(sku)}");
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<FeedCustomerDto>> GetCustomersAsync()
        => await httpClient.GetFromJsonAsync<List<FeedCustomerDto>>("api/feed/customers") ?? [];

    public async Task<FeedCustomerDto?> CreateCustomerAsync(FeedCustomerDto dto)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/customers", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<FeedCustomerDto>();
    }

    public async Task UpdateCustomerAsync(string code, FeedCustomerDto dto)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/customers/{Uri.EscapeDataString(code)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteCustomerAsync(string code)
    {
        var res = await httpClient.DeleteAsync($"api/feed/customers/{Uri.EscapeDataString(code)}");
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<FeedWarehouseLotDto>> GetLotsAsync()
        => await httpClient.GetFromJsonAsync<List<FeedWarehouseLotDto>>("api/feed/lots") ?? [];

    public async Task CreateLotAsync(FeedWarehouseLotDto dto)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/lots", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task UpdateLotAsync(string lotCode, FeedWarehouseLotDto dto)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/lots/{Uri.EscapeDataString(lotCode)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteLotAsync(string lotCode)
    {
        var res = await httpClient.DeleteAsync($"api/feed/lots/{Uri.EscapeDataString(lotCode)}");
        res.EnsureSuccessStatusCode();
    }

    public async Task RepackDamagedAsync(RepackDamagedRequest req)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/lots/repack", req);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<FeedSalesOrderDto>> GetOrdersAsync()
        => await httpClient.GetFromJsonAsync<List<FeedSalesOrderDto>>("api/feed/orders") ?? [];

    public async Task<FeedSalesOrderDto?> CreateOrderAsync(FeedSalesOrderDto dto)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/orders", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<FeedSalesOrderDto>();
    }

    public async Task UpdateOrderAsync(string orderCode, FeedSalesOrderDto dto)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/orders/{Uri.EscapeDataString(orderCode)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteOrderAsync(string orderCode)
    {
        var res = await httpClient.DeleteAsync($"api/feed/orders/{Uri.EscapeDataString(orderCode)}");
        res.EnsureSuccessStatusCode();
    }

    public async Task ApproveOrderAsync(string orderCode, bool approved, string note)
    {
        var res = await httpClient.PostAsync($"api/feed/orders/{Uri.EscapeDataString(orderCode)}/approve?approved={approved}&note={Uri.EscapeDataString(note)}", null);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<CodCollectionDto>> GetCodAsync()
        => await httpClient.GetFromJsonAsync<List<CodCollectionDto>>("api/feed/cod") ?? [];

    public async Task CreateCodAsync(CodCollectionDto dto)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/cod", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task UpdateCodAsync(string codCode, CodCollectionDto dto)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/cod/{Uri.EscapeDataString(codCode)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteCodAsync(string codCode)
    {
        var res = await httpClient.DeleteAsync($"api/feed/cod/{Uri.EscapeDataString(codCode)}");
        res.EnsureSuccessStatusCode();
    }

    public async Task ConfirmCodAsync(string codCode)
    {
        var res = await httpClient.PostAsync($"api/feed/cod/{Uri.EscapeDataString(codCode)}/confirm", null);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<DispatchTripDto>> GetDispatchAsync()
        => await httpClient.GetFromJsonAsync<List<DispatchTripDto>>("api/feed/dispatch") ?? [];

    public async Task CreateDispatchAsync(DispatchTripDto dto)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/dispatch", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task UpdateDispatchAsync(string tripCode, DispatchTripDto dto)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/dispatch/{Uri.EscapeDataString(tripCode)}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteDispatchAsync(string tripCode)
    {
        var res = await httpClient.DeleteAsync($"api/feed/dispatch/{Uri.EscapeDataString(tripCode)}");
        res.EnsureSuccessStatusCode();
    }

    public async Task ConfirmEpodAsync(string tripCode)
    {
        var res = await httpClient.PostAsync($"api/feed/dispatch/{Uri.EscapeDataString(tripCode)}/epod", null);
        res.EnsureSuccessStatusCode();
    }

    public async Task ResetDataAsync()
    {
        var res = await httpClient.PostAsync("api/feed/reset-data", null);
        res.EnsureSuccessStatusCode();
    }
}
