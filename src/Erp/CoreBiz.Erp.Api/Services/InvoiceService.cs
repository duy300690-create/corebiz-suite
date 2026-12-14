using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class InvoiceService(IAuditLogService auditLog) : IInvoiceService
{
    private readonly object _sync = new();
    private readonly List<InvoiceDto> _invoices =
    [
        new()
        {
            InvoiceCode = "HD-2026-001",
            InvoiceDate = DateTime.Today,
            OrderCode = "DH-2026-001",
            CustomerName = "Công ty Cơ điện Miền Nam",
            CustomerTaxCode = "0301234567",
            CustomerAddress = "KCN Tân Bình, TP. Hồ Chí Minh",
            PaymentMethod = "Chuyển khoản",
            VatPercent = 10,
            Status = "Đã thanh toán",
            Note = "Xuất hóa đơn điện tử đợt 1",
            Items =
            [
                new() { Sku = "SP-CNC-001", ItemName = "Linh kiện nhôm CNC A1", Unit = "Cái", Quantity = 300, UnitPrice = 290_000 },
                new() { Sku = "SP-ELC-002", ItemName = "Vỏ tủ điều khiển công nghiệp B2", Unit = "Bộ", Quantity = 20, UnitPrice = 1_950_000 }
            ]
        },
        new()
        {
            InvoiceCode = "HD-2026-002",
            InvoiceDate = DateTime.Today,
            OrderCode = "DH-2026-002",
            CustomerName = "Tập đoàn Thiết bị Tự động TechVina",
            CustomerTaxCode = "3700554433",
            CustomerAddress = "KCN VSIP I, Thuận An, Bình Dương",
            PaymentMethod = "Chuyển khoản",
            VatPercent = 10,
            Status = "Đã xuất hóa đơn",
            Note = "Hóa đơn tạm ứng đợt giao hàng đầu",
            Items =
            [
                new() { Sku = "SP-ELC-002", ItemName = "Vỏ tủ điều khiển công nghiệp B2", Unit = "Bộ", Quantity = 50, UnitPrice = 1_950_000 }
            ]
        },
        new()
        {
            InvoiceCode = "HD-2026-003",
            InvoiceDate = DateTime.Today.AddDays(-1),
            OrderCode = "DH-2026-003",
            CustomerName = "Nhà máy Chế tạo Hoàng Gia",
            CustomerTaxCode = "0319988776",
            CustomerAddress = "KCN Amata, Biên Hòa, Đồng Nai",
            PaymentMethod = "Tiền mặt",
            VatPercent = 8,
            Status = "Đã xuất hóa đơn",
            Note = "Giao hàng kèm biên bản nghiệm thu",
            Items =
            [
                new() { Sku = "SP-STL-004", ItemName = "Khung gá thép không gỉ C5", Unit = "Cái", Quantity = 80, UnitPrice = 1_150_000 }
            ]
        }
    ];

    private int _nextNumber = 4;

    public Task<IReadOnlyList<InvoiceDto>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            IEnumerable<InvoiceDto> query = _invoices;

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.Date;
                query = query.Where(x => x.InvoiceDate.HasValue && x.InvoiceDate.Value.Date >= start);
            }

            if (toDate.HasValue)
            {
                var end = toDate.Value.Date;
                query = query.Where(x => x.InvoiceDate.HasValue && x.InvoiceDate.Value.Date <= end);
            }

            return Task.FromResult<IReadOnlyList<InvoiceDto>>(query.ToList());
        }
    }

    public Task<InvoiceDto> CreateAsync(InvoiceDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.InvoiceCode))
            {
                dto.InvoiceCode = $"HD-2026-{_nextNumber++:D3}";
            }

            _invoices.Insert(0, dto);
        }

        auditLog.Record("Kế toán", "Hóa đơn", "Xuất hóa đơn", $"{dto.InvoiceCode}: {dto.CustomerName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<InvoiceDto?> UpdateAsync(string invoiceCode, InvoiceDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InvoiceDto? existing;
        lock (_sync)
        {
            existing = _invoices.FirstOrDefault(x => x.InvoiceCode.Equals(invoiceCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<InvoiceDto?>(null);

            existing.InvoiceDate = dto.InvoiceDate;
            existing.OrderCode = dto.OrderCode;
            existing.CustomerName = dto.CustomerName;
            existing.CustomerTaxCode = dto.CustomerTaxCode;
            existing.CustomerAddress = dto.CustomerAddress;
            existing.PaymentMethod = dto.PaymentMethod;
            existing.VatPercent = dto.VatPercent;
            existing.Status = dto.Status;
            existing.Note = dto.Note;
            existing.Items = dto.Items;
        }

        auditLog.Record("Kế toán", "Hóa đơn", "Cập nhật hóa đơn", $"{existing.InvoiceCode} - {existing.Status}");
        return Task.FromResult<InvoiceDto?>(existing);
    }

    public Task<bool> DeleteAsync(string invoiceCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InvoiceDto? existing;
        lock (_sync)
        {
            existing = _invoices.FirstOrDefault(x => x.InvoiceCode.Equals(invoiceCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _invoices.Remove(existing);
        }

        auditLog.Record("Kế toán", "Hóa đơn", "Xóa hóa đơn", $"{existing.InvoiceCode} - {existing.CustomerName}");
        return Task.FromResult(true);
    }

    public Task<int> DeleteByOrderCodeAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(orderCode)) return Task.FromResult(0);

        int removed;
        lock (_sync)
        {
            removed = _invoices.RemoveAll(x => x.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
        }

        if (removed > 0)
        {
            auditLog.Record("Kế toán", "Hóa đơn", "Xóa đồng bộ theo đơn hàng", $"Đã xóa {removed} hóa đơn thuộc đơn {orderCode}");
        }

        return Task.FromResult(removed);
    }

    public Task<int> DeleteByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(customerName)) return Task.FromResult(0);

        int removed;
        lock (_sync)
        {
            removed = _invoices.RemoveAll(x => x.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase));
        }

        if (removed > 0)
        {
            auditLog.Record("Kế toán", "Hóa đơn", "Xóa đồng bộ theo khách hàng", $"Đã xóa {removed} hóa đơn của {customerName}");
        }

        return Task.FromResult(removed);
    }

    public Task<int> RemoveItemsBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(sku)) return Task.FromResult(0);

        var removedLines = 0;
        var removedInvoices = 0;
        lock (_sync)
        {
            foreach (var invoice in _invoices)
            {
                removedLines += invoice.Items.RemoveAll(i => i.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            }

            removedInvoices = _invoices.RemoveAll(inv => inv.Items.Count == 0);
        }

        if (removedLines > 0 || removedInvoices > 0)
        {
            auditLog.Record("Kế toán", "Hóa đơn", "Xóa đồng bộ theo sản phẩm", $"SKU {sku}: đã gỡ {removedLines} dòng hàng và xóa {removedInvoices} hóa đơn trống");
        }

        return Task.FromResult(removedLines);
    }
}

