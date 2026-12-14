using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CustomerDto> CreateAsync(CustomerDto dto, CancellationToken cancellationToken = default);
    Task<CustomerDto?> UpdateAsync(string customerCode, CustomerDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string customerCode, CancellationToken cancellationToken = default);
    Task<int> ImportAsync(IReadOnlyList<CustomerDto> items, CancellationToken cancellationToken = default);
}

