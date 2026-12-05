using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class PurchasingApiService(HttpClient httpClient)
{
    public async Task<List<SupplierDto>> GetSuppliersAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<SupplierDto>>("api/purchasing/suppliers");
        return items ?? [];
    }

    public async Task<SupplierDto?> CreateSupplierAsync(SupplierDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/purchasing/suppliers", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SupplierDto>();
    }

    public async Task<SupplierDto?> UpdateSupplierAsync(string supplierCode, SupplierDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/purchasing/suppliers/{Uri.EscapeDataString(supplierCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SupplierDto>();
    }

    public async Task DeleteSupplierAsync(string supplierCode)
    {
        var response = await httpClient.DeleteAsync($"api/purchasing/suppliers/{Uri.EscapeDataString(supplierCode)}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<PurchaseOrderDto>> GetOrdersAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<PurchaseOrderDto>>("api/purchasing/orders");
        return items ?? [];
    }

    public async Task<PurchaseOrderDto?> CreateOrderAsync(PurchaseOrderDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/purchasing/orders", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>();
    }

    public async Task<PurchaseOrderDto?> UpdateOrderAsync(string poCode, PurchaseOrderDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/purchasing/orders/{Uri.EscapeDataString(poCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PurchaseOrderDto>();
    }

    public async Task DeleteOrderAsync(string poCode)
    {
        var response = await httpClient.DeleteAsync($"api/purchasing/orders/{Uri.EscapeDataString(poCode)}");
        response.EnsureSuccessStatusCode();
    }
}

