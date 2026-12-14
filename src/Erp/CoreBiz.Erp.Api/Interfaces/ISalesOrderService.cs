using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ISalesOrderService
{
    Task<IReadOnlyList<SalesOrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SalesOrderDto> CreateAsync(SalesOrderDto dto, CancellationToken cancellationToken = default);
    Task<SalesOrderDto?> UpdateAsync(string orderCode, SalesOrderDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string orderCode, CancellationToken cancellationToken = default);
    Task<int> DeleteByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default);
}

