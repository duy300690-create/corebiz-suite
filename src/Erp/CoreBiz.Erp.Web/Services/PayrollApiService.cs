using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class PayrollApiService(HttpClient httpClient)
{
    public async Task<List<PayrollEntryDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<PayrollEntryDto>>("api/payroll");
        return items ?? [];
    }

    public async Task<PayrollEntryDto?> CreateAsync(PayrollEntryDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/payroll", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PayrollEntryDto>();
    }

    public async Task<PayrollEntryDto?> UpdateAsync(string payrollCode, PayrollEntryDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/payroll/{Uri.EscapeDataString(payrollCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PayrollEntryDto>();
    }

    public async Task DeleteAsync(string payrollCode)
    {
        var response = await httpClient.DeleteAsync($"api/payroll/{Uri.EscapeDataString(payrollCode)}");
        response.EnsureSuccessStatusCode();
    }
}

