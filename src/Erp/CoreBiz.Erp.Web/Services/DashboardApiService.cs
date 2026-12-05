using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class DashboardApiService(HttpClient httpClient)
{
    public async Task<DashboardSummaryDto?> GetSummaryAsync()
    {
        return await httpClient.GetFromJsonAsync<DashboardSummaryDto>("api/dashboard");
    }
}

