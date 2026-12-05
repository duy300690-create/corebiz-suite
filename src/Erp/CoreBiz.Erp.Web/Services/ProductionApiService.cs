using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class ProductionApiService(HttpClient httpClient)
{
    public async Task<List<ProductionOrderDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<ProductionOrderDto>>("api/production");
        return items ?? [];
    }

    public async Task<ProductionOrderDto?> CreateAsync(ProductionOrderDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/production", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductionOrderDto>();
    }

    public async Task<ProductionOrderDto?> UpdateAsync(string orderCode, ProductionOrderDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/production/{Uri.EscapeDataString(orderCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductionOrderDto>();
    }

    public async Task DeleteAsync(string orderCode)
    {
        var response = await httpClient.DeleteAsync($"api/production/{Uri.EscapeDataString(orderCode)}");
        response.EnsureSuccessStatusCode();
    }
}

