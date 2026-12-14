using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IPayrollService
{
    Task<IReadOnlyList<PayrollEntryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PayrollEntryDto> CreateAsync(PayrollEntryDto dto, CancellationToken cancellationToken = default);
    Task<PayrollEntryDto?> UpdateAsync(string payrollCode, PayrollEntryDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string payrollCode, CancellationToken cancellationToken = default);
    Task<int> DeleteByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default);
}
