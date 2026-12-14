using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class PurchasingApiService(HttpClient httpClient)
{
    public async Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken cancellationToken = default)
    {
        var items = await httpClient.GetFromJsonAsync<List<SupplierDto>>("api/purchasing/suppliers", cancellationToken);
        return items ?? [];
    }

    public async Task<SupplierDto?> CreateSupplierAsync(SupplierDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/purchasing/suppliers", dto, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SupplierDto>(cancellationToken);
    }

    public async Task<SupplierDto?> UpdateSupplierAsync(string supplierCode, SupplierDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync($"api/purchasing/suppliers/{Uri.EscapeDataString(supplierCode)}", dto, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SupplierDto>(cancellationToken);
    }

    public async Task DeleteSupplierAsync(string supplierCode, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"api/purchasing/suppliers/{Uri.EscapeDataString(supplierCode)}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<PurchaseOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        var items = await httpClient.GetFromJsonAsync<List<PurchaseOrderDto>>("api/purchasing/orders", cancellationToken);
        return items ?? [];
    }

    public async Task<PurchaseOrderDto?> CreateOrderAsync(PurchaseOrderDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/purchasing/orders", dto, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>(cancellationToken);
    }

    public async Task<PurchaseOrderDto?> UpdateOrderAsync(string poCode, PurchaseOrderDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync($"api/purchasing/orders/{Uri.EscapeDataString(poCode)}", dto, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>(cancellationToken);
    }

    public async Task DeleteOrderAsync(string poCode, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"api/purchasing/orders/{Uri.EscapeDataString(poCode)}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}

