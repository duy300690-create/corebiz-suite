using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class HrApiService(HttpClient httpClient)
    : BaseCrudApiService<EmployeeDto>(httpClient, "api/hr")
{
    public Task<int> ImportAsync(List<EmployeeDto> items, CancellationToken cancellationToken = default)
        => ImportItemsAsync(items, cancellationToken);
}
