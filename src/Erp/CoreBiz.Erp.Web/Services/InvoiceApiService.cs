using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class InvoiceApiService(HttpClient httpClient)
{
    public async Task<List<InvoiceDto>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var queryParts = new List<string>();
        if (fromDate.HasValue) queryParts.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
        if (toDate.HasValue) queryParts.Add($"toDate={toDate.Value:yyyy-MM-dd}");

        var url = queryParts.Count == 0
            ? "api/invoices"
            : $"api/invoices?{string.Join("&", queryParts)}";

        var items = await httpClient.GetFromJsonAsync<List<InvoiceDto>>(url);
        return items ?? [];
    }

    public async Task<InvoiceDto?> CreateAsync(InvoiceDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/invoices", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InvoiceDto>();
    }

    public async Task<InvoiceDto?> UpdateAsync(string invoiceCode, InvoiceDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/invoices/{Uri.EscapeDataString(invoiceCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InvoiceDto>();
    }

    public async Task DeleteAsync(string invoiceCode)
    {
        var response = await httpClient.DeleteAsync($"api/invoices/{Uri.EscapeDataString(invoiceCode)}");
        response.EnsureSuccessStatusCode();
    }
}

