using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class AuditLogApiService(HttpClient httpClient)
{
    public async Task<List<AuditLogDto>> GetRecentAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<AuditLogDto>>("api/auditlogs");
        return items ?? [];
    }
}

