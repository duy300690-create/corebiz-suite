using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IProductionService
{
    Task<IReadOnlyList<ProductionOrderDto>> GetAllAsync();
    Task<ProductionOrderDto> CreateAsync(ProductionOrderDto dto);
}
