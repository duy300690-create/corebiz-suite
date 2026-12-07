using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync();
    Task<CustomerDto> CreateAsync(CustomerDto dto);
    Task<CustomerDto?> UpdateAsync(string customerCode, CustomerDto dto);
    Task<bool> DeleteAsync(string customerCode);
    Task<int> ImportAsync(IReadOnlyList<CustomerDto> items);
}

