using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class SalesOrderApiService(HttpClient httpClient)
{
    public async Task<List<SalesOrderDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<SalesOrderDto>>("api/salesorders");
        return items ?? [];
    }

    public async Task<SalesOrderDto?> CreateAsync(SalesOrderDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/salesorders", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SalesOrderDto>();
    }

    public async Task<SalesOrderDto?> UpdateAsync(string orderCode, SalesOrderDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/salesorders/{Uri.EscapeDataString(orderCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SalesOrderDto>();
    }

    public async Task DeleteAsync(string orderCode)
    {
        var response = await httpClient.DeleteAsync($"api/salesorders/{Uri.EscapeDataString(orderCode)}");
        response.EnsureSuccessStatusCode();
    }
}

