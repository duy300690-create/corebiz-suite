using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IAccountingService
{
    Task<IReadOnlyList<AccountingVoucherDto>> GetAllAsync();
    Task<AccountingVoucherDto> CreateAsync(AccountingVoucherDto dto);
}
