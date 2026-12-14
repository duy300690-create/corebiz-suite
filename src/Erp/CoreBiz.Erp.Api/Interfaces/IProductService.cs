using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductDto?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(ProductDto dto, CancellationToken cancellationToken = default);
    Task<ProductDto?> UpdateAsync(string sku, ProductDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string sku, CancellationToken cancellationToken = default);
    Task<int> ImportAsync(IReadOnlyList<ProductDto> items, CancellationToken cancellationToken = default);
}

