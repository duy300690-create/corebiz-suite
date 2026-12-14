using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceDto>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
    Task<InvoiceDto> CreateAsync(InvoiceDto dto, CancellationToken cancellationToken = default);
    Task<InvoiceDto?> UpdateAsync(string invoiceCode, InvoiceDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string invoiceCode, CancellationToken cancellationToken = default);
    Task<int> DeleteByOrderCodeAsync(string orderCode, CancellationToken cancellationToken = default);
    Task<int> DeleteByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default);
    Task<int> RemoveItemsBySkuAsync(string sku, CancellationToken cancellationToken = default);
}

