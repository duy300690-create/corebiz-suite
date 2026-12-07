using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ISalesOrderService
{
    Task<IReadOnlyList<SalesOrderDto>> GetAllAsync();
    Task<SalesOrderDto> CreateAsync(SalesOrderDto dto);
    Task<SalesOrderDto?> UpdateAsync(string orderCode, SalesOrderDto dto);
    Task<bool> DeleteAsync(string orderCode);
}

