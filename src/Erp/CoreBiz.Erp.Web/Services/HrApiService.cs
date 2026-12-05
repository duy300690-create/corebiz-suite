using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class HrApiService(HttpClient httpClient)
{
    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<EmployeeDto>>("api/hr");
        return items ?? [];
    }

    public async Task<EmployeeDto?> CreateAsync(EmployeeDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/hr", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EmployeeDto>();
    }

    public async Task<EmployeeDto?> UpdateAsync(string employeeCode, EmployeeDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/hr/{Uri.EscapeDataString(employeeCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EmployeeDto>();
    }

    public async Task DeleteAsync(string employeeCode)
    {
        var response = await httpClient.DeleteAsync($"api/hr/{Uri.EscapeDataString(employeeCode)}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<int> ImportAsync(List<EmployeeDto> items)
    {
        var response = await httpClient.PostAsJsonAsync("api/hr/import", items);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }
}

