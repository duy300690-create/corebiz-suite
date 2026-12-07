using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetBySkuAsync(string sku);
    Task<ProductDto> CreateAsync(ProductDto dto);
    Task<ProductDto?> UpdateAsync(string sku, ProductDto dto);
    Task<bool> DeleteAsync(string sku);
    Task<int> ImportAsync(IReadOnlyList<ProductDto> items);
}

