using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceDto>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<InvoiceDto> CreateAsync(InvoiceDto dto);
    Task<InvoiceDto?> UpdateAsync(string invoiceCode, InvoiceDto dto);
    Task<bool> DeleteAsync(string invoiceCode);
}

