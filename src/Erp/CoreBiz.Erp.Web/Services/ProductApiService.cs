using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class ProductApiService(HttpClient httpClient)
    : BaseCrudApiService<ProductDto>(httpClient, "api/products")
{
    public Task<int> ImportAsync(List<ProductDto> items, CancellationToken cancellationToken = default)
        => ImportItemsAsync(items, cancellationToken);
}
