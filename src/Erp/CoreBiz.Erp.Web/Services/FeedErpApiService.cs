using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class FeedErpApiService(HttpClient httpClient)
{
    public async Task<FeedDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<FeedDashboardDto>("api/feed/dashboard", cancellationToken) ?? new();

    public async Task<PeriodLockStatusDto?> TogglePeriodLockAsync(string actor, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsync($"api/feed/period-lock/toggle?actor={Uri.EscapeDataString(actor)}", null, cancellationToken);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<PeriodLockStatusDto>(cancellationToken);
    }

    public async Task<List<FeedSkuDto>> GetSkusAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<FeedSkuDto>>("api/feed/skus", cancellationToken) ?? [];

    public async Task<FeedSkuDto?> CreateSkuAsync(FeedSkuDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/skus", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<FeedSkuDto>(cancellationToken);
    }

    public async Task UpdateSkuAsync(string sku, FeedSkuDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/skus/{Uri.EscapeDataString(sku)}", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteSkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"api/feed/skus/{Uri.EscapeDataString(sku)}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<FeedCustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<FeedCustomerDto>>("api/feed/customers", cancellationToken) ?? [];

    public async Task<FeedCustomerDto?> CreateCustomerAsync(FeedCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/customers", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<FeedCustomerDto>(cancellationToken);
    }

    public async Task UpdateCustomerAsync(string code, FeedCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/customers/{Uri.EscapeDataString(code)}", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteCustomerAsync(string code, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"api/feed/customers/{Uri.EscapeDataString(code)}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<FeedWarehouseLotDto>> GetLotsAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<FeedWarehouseLotDto>>("api/feed/lots", cancellationToken) ?? [];

    public async Task CreateLotAsync(FeedWarehouseLotDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/lots", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task UpdateLotAsync(string lotCode, FeedWarehouseLotDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/lots/{Uri.EscapeDataString(lotCode)}", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteLotAsync(string lotCode, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"api/feed/lots/{Uri.EscapeDataString(lotCode)}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task RepackDamagedAsync(RepackDamagedRequest req, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/lots/repack", req, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<FeedSalesOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<FeedSalesOrderDto>>("api/feed/orders", cancellationToken) ?? [];

    public async Task<FeedSalesOrderDto?> CreateOrderAsync(FeedSalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/orders", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<FeedSalesOrderDto>(cancellationToken);
    }

    public async Task UpdateOrderAsync(string orderCode, FeedSalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/orders/{Uri.EscapeDataString(orderCode)}", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteOrderAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"api/feed/orders/{Uri.EscapeDataString(orderCode)}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task ApproveOrderAsync(string orderCode, bool approved, string note, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsync($"api/feed/orders/{Uri.EscapeDataString(orderCode)}/approve?approved={approved}&note={Uri.EscapeDataString(note)}", null, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<CodCollectionDto>> GetCodAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<CodCollectionDto>>("api/feed/cod", cancellationToken) ?? [];

    public async Task CreateCodAsync(CodCollectionDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/cod", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task UpdateCodAsync(string codCode, CodCollectionDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/cod/{Uri.EscapeDataString(codCode)}", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteCodAsync(string codCode, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"api/feed/cod/{Uri.EscapeDataString(codCode)}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task ConfirmCodAsync(string codCode, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsync($"api/feed/cod/{Uri.EscapeDataString(codCode)}/confirm", null, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<DispatchTripDto>> GetDispatchAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<DispatchTripDto>>("api/feed/dispatch", cancellationToken) ?? [];

    public async Task CreateDispatchAsync(DispatchTripDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsJsonAsync("api/feed/dispatch", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task UpdateDispatchAsync(string tripCode, DispatchTripDto dto, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PutAsJsonAsync($"api/feed/dispatch/{Uri.EscapeDataString(tripCode)}", dto, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteDispatchAsync(string tripCode, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.DeleteAsync($"api/feed/dispatch/{Uri.EscapeDataString(tripCode)}", cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task ConfirmEpodAsync(string tripCode, CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsync($"api/feed/dispatch/{Uri.EscapeDataString(tripCode)}/epod", null, cancellationToken);
        res.EnsureSuccessStatusCode();
    }

    public async Task ResetDataAsync(CancellationToken cancellationToken = default)
    {
        var res = await httpClient.PostAsync("api/feed/reset-data", null, cancellationToken);
        res.EnsureSuccessStatusCode();
    }
}
