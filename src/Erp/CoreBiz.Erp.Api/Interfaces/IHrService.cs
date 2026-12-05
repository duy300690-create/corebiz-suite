using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IHrService
{
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto> CreateAsync(EmployeeDto dto);
    Task<EmployeeDto?> UpdateAsync(string employeeCode, EmployeeDto dto);
    Task<bool> DeleteAsync(string employeeCode);
    Task<int> ImportAsync(IReadOnlyList<EmployeeDto> items);
}
