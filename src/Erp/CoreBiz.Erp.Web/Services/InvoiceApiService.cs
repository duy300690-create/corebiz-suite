using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class InvoiceApiService(HttpClient httpClient)
    : BaseCrudApiService<InvoiceDto>(httpClient, "api/invoices")
{
    public async Task<List<InvoiceDto>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
    {
        var queryParts = new List<string>();
        if (fromDate.HasValue) queryParts.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
        if (toDate.HasValue) queryParts.Add($"toDate={toDate.Value:yyyy-MM-dd}");

        var url = queryParts.Count == 0
            ? Endpoint
            : $"{Endpoint}?{string.Join("&", queryParts)}";

        var items = await HttpClient.GetFromJsonAsync<List<InvoiceDto>>(url, cancellationToken);
        return items ?? [];
    }
}
