using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class CustomerService(
    IAuditLogService auditLog,
    ISalesOrderService salesOrderService,
    IInvoiceService invoiceService,
    ITradeDossierService tradeDossierService) : ICustomerService
{
    private readonly object _sync = new();
    private readonly List<CustomerDto> _customers =
    [
        new()
        {
            CustomerCode = "KH-001",
            CompanyName = "Công ty Cơ điện Miền Nam",
            ContactPerson = "Phạm Quốc Hưng",
            Phone = "0908111222",
            Email = "hung.pham@codienmiennam.vn",
            Segment = "Doanh nghiệp (B2B)",
            CreditLimit = 500_000_000,
            Note = "Khách hàng chiến lược đặt hàng định kỳ hàng tháng"
        },
        new()
        {
            CustomerCode = "KH-002",
            CompanyName = "Tập đoàn Thiết bị Tự động TechVina",
            ContactPerson = "Ngô Thu Trang",
            Phone = "0913444555",
            Email = "trang.ngo@techvina.vn",
            Segment = "OEM / Đối tác lớn",
            CreditLimit = 1_000_000_000,
            Note = "Yêu cầu chứng chỉ kiểm định chất lượng CO/CQ kèm theo"
        }
    ];

    private int _nextCustomerNumber = 3;

    public Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<CustomerDto>>(_customers.ToList());
        }
    }

    public Task<CustomerDto> CreateAsync(CustomerDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerCode))
            {
                dto.CustomerCode = $"KH-{_nextCustomerNumber++:D3}";
            }

            _customers.Insert(0, dto);
        }

        auditLog.Record("Kinh doanh", "CRM", "Thêm khách hàng", $"{dto.CustomerCode} - {dto.CompanyName}");
        return Task.FromResult(dto);
    }

    public Task<CustomerDto?> UpdateAsync(string customerCode, CustomerDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        CustomerDto? existing;
        lock (_sync)
        {
            existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(customerCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<CustomerDto?>(null);

            existing.CompanyName = dto.CompanyName;
            existing.ContactPerson = dto.ContactPerson;
            existing.Phone = dto.Phone;
            existing.Email = dto.Email;
            existing.Segment = dto.Segment;
            existing.CreditLimit = dto.CreditLimit;
            existing.Note = dto.Note;
        }

        auditLog.Record("Kinh doanh", "CRM", "Cập nhật khách hàng", $"{existing.CustomerCode} - {existing.CompanyName}");
        return Task.FromResult<CustomerDto?>(existing);
    }

    public async Task<bool> DeleteAsync(string customerCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        CustomerDto? existing;
        lock (_sync)
        {
            existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(customerCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _customers.Remove(existing);
        }

        await salesOrderService.DeleteByCustomerNameAsync(existing.CompanyName, cancellationToken);
        await invoiceService.DeleteByCustomerNameAsync(existing.CompanyName, cancellationToken);
        await tradeDossierService.DeleteByPartnerAsync(existing.CustomerCode, existing.CompanyName, cancellationToken);

        auditLog.Record("Kinh doanh", "CRM", "Xóa khách hàng", $"{existing.CustomerCode} - {existing.CompanyName}");
        return true;
    }

    public Task<int> ImportAsync(IReadOnlyList<CustomerDto> items, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var importedCount = 0;
        lock (_sync)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.CompanyName)) continue;
                if (string.IsNullOrWhiteSpace(item.CustomerCode))
                {
                    item.CustomerCode = $"KH-{_nextCustomerNumber++:D3}";
                }

                var existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(item.CustomerCode, StringComparison.OrdinalIgnoreCase));
                if (existing is not null)
                {
                    existing.CompanyName = item.CompanyName;
                    existing.ContactPerson = item.ContactPerson;
                    existing.Phone = item.Phone;
                    existing.Email = item.Email;
                    existing.Segment = item.Segment;
                    existing.CreditLimit = item.CreditLimit;
                    existing.Note = item.Note;
                }
                else
                {
                    _customers.Insert(0, item);
                }

                importedCount++;
            }
        }

        if (importedCount > 0)
        {
            auditLog.Record("Kinh doanh", "CRM", "Import CSV", $"Đã nhập/cập nhật {importedCount} khách hàng.");
        }

        return Task.FromResult(importedCount);
    }
}

