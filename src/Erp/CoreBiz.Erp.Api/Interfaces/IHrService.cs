using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IHrService
{
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeDto> CreateAsync(EmployeeDto dto, CancellationToken cancellationToken = default);
    Task<EmployeeDto?> UpdateAsync(string employeeCode, EmployeeDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string employeeCode, CancellationToken cancellationToken = default);
    Task<int> ImportAsync(IReadOnlyList<EmployeeDto> items, CancellationToken cancellationToken = default);
}
