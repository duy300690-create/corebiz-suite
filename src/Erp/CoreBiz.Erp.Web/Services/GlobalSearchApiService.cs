using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class GlobalSearchApiService(HttpClient httpClient)
{
    public async Task<List<GlobalCodeSearchResultDto>> SearchByCodeAsync(string? code, string? nhom = null, CancellationToken cancellationToken = default)
    {
        var query = string.IsNullOrWhiteSpace(code) ? string.Empty : Uri.EscapeDataString(code.Trim());
        var group = string.IsNullOrWhiteSpace(nhom) ? string.Empty : Uri.EscapeDataString(nhom.Trim());
        var url = $"api/search?code={query}&nhom={group}";
        var items = await httpClient.GetFromJsonAsync<List<GlobalCodeSearchResultDto>>(url, cancellationToken);
        return items ?? [];
    }
}

