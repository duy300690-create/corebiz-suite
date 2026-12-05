using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IAccountingService
{
    Task<IReadOnlyList<AccountingVoucherDto>> GetAllAsync();
    Task<AccountingVoucherDto> CreateAsync(AccountingVoucherDto dto);
    Task<AccountingVoucherDto?> UpdateAsync(string voucherCode, AccountingVoucherDto dto);
    Task<bool> DeleteAsync(string voucherCode);
    Task<int> ImportAsync(IReadOnlyList<AccountingVoucherDto> items);
}
