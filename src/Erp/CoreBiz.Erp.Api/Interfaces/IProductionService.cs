using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IProductionService
{
    Task<IReadOnlyList<ProductionOrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductionOrderDto> CreateAsync(ProductionOrderDto dto, CancellationToken cancellationToken = default);
    Task<ProductionOrderDto?> UpdateAsync(string orderCode, ProductionOrderDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string orderCode, CancellationToken cancellationToken = default);
    Task<int> DeleteByProductNameAsync(string productName, CancellationToken cancellationToken = default);
}
