using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class CustomerApiService(HttpClient httpClient)
{
    public async Task<List<CustomerDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<CustomerDto>>("api/customers");
        return items ?? [];
    }

    public async Task<CustomerDto?> CreateAsync(CustomerDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/customers", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CustomerDto>();
    }

    public async Task<CustomerDto?> UpdateAsync(string customerCode, CustomerDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/customers/{Uri.EscapeDataString(customerCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CustomerDto>();
    }

    public async Task DeleteAsync(string customerCode)
    {
        var response = await httpClient.DeleteAsync($"api/customers/{Uri.EscapeDataString(customerCode)}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<int> ImportAsync(List<CustomerDto> items)
    {
        var response = await httpClient.PostAsJsonAsync("api/customers/import", items);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }
}

