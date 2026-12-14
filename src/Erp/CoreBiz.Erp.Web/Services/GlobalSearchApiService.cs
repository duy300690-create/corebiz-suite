using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class GlobalSearchApiService(HttpClient httpClient)
{
    public async Task<List<GlobalCodeSearchResultDto>> SearchByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return [];

        var url = $"api/search?code={Uri.EscapeDataString(code.Trim())}";
        var items = await httpClient.GetFromJsonAsync<List<GlobalCodeSearchResultDto>>(url, cancellationToken);
        return items ?? [];
    }
}

