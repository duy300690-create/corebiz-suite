using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IPayrollService
{
    Task<IReadOnlyList<PayrollEntryDto>> GetAllAsync();
    Task<PayrollEntryDto> CreateAsync(PayrollEntryDto dto);
}
