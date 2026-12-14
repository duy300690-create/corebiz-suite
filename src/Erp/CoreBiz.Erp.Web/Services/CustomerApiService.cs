using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class CustomerApiService(HttpClient httpClient)
    : BaseCrudApiService<CustomerDto>(httpClient, "api/customers")
{
    public Task<int> ImportAsync(List<CustomerDto> items, CancellationToken cancellationToken = default)
        => ImportItemsAsync(items, cancellationToken);
}
