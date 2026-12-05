using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class AccountingApiService(HttpClient httpClient)
{
    public async Task<List<AccountingVoucherDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<AccountingVoucherDto>>("api/accounting");
        return items ?? [];
    }

    public async Task<AccountingVoucherDto?> CreateAsync(AccountingVoucherDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/accounting", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AccountingVoucherDto>();
    }

    public async Task<AccountingVoucherDto?> UpdateAsync(string voucherCode, AccountingVoucherDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/accounting/{Uri.EscapeDataString(voucherCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AccountingVoucherDto>();
    }

    public async Task DeleteAsync(string voucherCode)
    {
        var response = await httpClient.DeleteAsync($"api/accounting/{Uri.EscapeDataString(voucherCode)}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<int> ImportAsync(List<AccountingVoucherDto> items)
    {
        var response = await httpClient.PostAsJsonAsync("api/accounting/import", items);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }
}

