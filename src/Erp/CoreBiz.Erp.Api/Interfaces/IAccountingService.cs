using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IAccountingService
{
    Task<IReadOnlyList<AccountingVoucherDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AccountingVoucherDto> CreateAsync(AccountingVoucherDto dto, CancellationToken cancellationToken = default);
    Task<AccountingVoucherDto?> UpdateAsync(string voucherCode, AccountingVoucherDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string voucherCode, CancellationToken cancellationToken = default);
    Task<int> ImportAsync(IReadOnlyList<AccountingVoucherDto> items, CancellationToken cancellationToken = default);
}
