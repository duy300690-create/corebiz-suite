using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class SalesOrderService(IAuditLogService auditLog) : ISalesOrderService
{
    private readonly List<SalesOrderDto> _orders =
    [
        new()
        {
            OrderCode = "DH-2026-001",
            CustomerName = "Công ty Cơ điện Miền Nam",
            ProductSummary = "Linh kiện nhôm CNC A1 x300, Vỏ tủ B2 x20",
            OrderDate = DateTime.Today.AddDays(-5),
            DeliveryDate = DateTime.Today.AddDays(2),
            TotalAmount = 126_000_000,
            PaymentStatus = "Đã thanh toán",
            Status = "Đang giao hàng"
        },
        new()
        {
            OrderCode = "DH-2026-002",
            CustomerName = "Tập đoàn Thiết bị Tự động TechVina",
            ProductSummary = "Vỏ tủ điều khiển công nghiệp B2 x50",
            OrderDate = DateTime.Today.AddDays(-2),
            DeliveryDate = DateTime.Today.AddDays(6),
            TotalAmount = 97_500_000,
            PaymentStatus = "Đặt cọc 50%",
            Status = "Đang sản xuất"
        },
        new()
        {
            OrderCode = "DH-2026-003",
            CustomerName = "Nhà máy Chế tạo Hoàng Gia",
            ProductSummary = "Khung gá thép không gỉ C5 x80",
            OrderDate = DateTime.Today,
            DeliveryDate = DateTime.Today.AddDays(10),
            TotalAmount = 92_000_000,
            PaymentStatus = "Chưa thanh toán",
            Status = "Chờ xác nhận"
        }
    ];

    private int _nextOrderNumber = 4;

    public Task<IReadOnlyList<SalesOrderDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<SalesOrderDto>>(_orders.ToList());

    public Task<SalesOrderDto> CreateAsync(SalesOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.OrderCode))
        {
            dto.OrderCode = $"DH-2026-{_nextOrderNumber++:D3}";
        }

        _orders.Insert(0, dto);
        auditLog.Record("Kinh doanh", "Bán hàng", "Tạo đơn bán hàng", $"{dto.OrderCode}: {dto.CustomerName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<SalesOrderDto?> UpdateAsync(string orderCode, SalesOrderDto dto)
    {
        var existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult<SalesOrderDto?>(null);

        existing.CustomerName = dto.CustomerName;
        existing.ProductSummary = dto.ProductSummary;
        existing.OrderDate = dto.OrderDate;
        existing.DeliveryDate = dto.DeliveryDate;
        existing.TotalAmount = dto.TotalAmount;
        existing.PaymentStatus = dto.PaymentStatus;
        existing.Status = dto.Status;

        auditLog.Record("Kinh doanh", "Bán hàng", "Sửa đơn bán hàng", $"{existing.OrderCode}: {existing.CustomerName} ({existing.Status})");
        return Task.FromResult<SalesOrderDto?>(existing);
    }

    public Task<bool> DeleteAsync(string orderCode)
    {
        var existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult(false);

        _orders.Remove(existing);
        auditLog.Record("Kinh doanh", "Bán hàng", "Xóa đơn bán hàng", $"{existing.OrderCode}: {existing.CustomerName}");
        return Task.FromResult(true);
    }
}

public class CustomerService(IAuditLogService auditLog) : ICustomerService
{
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

    public Task<IReadOnlyList<CustomerDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<CustomerDto>>(_customers.ToList());

    public Task<CustomerDto> CreateAsync(CustomerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerCode))
        {
            dto.CustomerCode = $"KH-{_nextCustomerNumber++:D3}";
        }

        _customers.Insert(0, dto);
        auditLog.Record("Kinh doanh", "CRM", "Thêm khách hàng", $"{dto.CustomerCode} - {dto.CompanyName}");
        return Task.FromResult(dto);
    }

    public Task<CustomerDto?> UpdateAsync(string customerCode, CustomerDto dto)
    {
        var existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(customerCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult<CustomerDto?>(null);

        existing.CompanyName = dto.CompanyName;
        existing.ContactPerson = dto.ContactPerson;
        existing.Phone = dto.Phone;
        existing.Email = dto.Email;
        existing.Segment = dto.Segment;
        existing.CreditLimit = dto.CreditLimit;
        existing.Note = dto.Note;

        auditLog.Record("Kinh doanh", "CRM", "Cập nhật khách hàng", $"{existing.CustomerCode} - {existing.CompanyName}");
        return Task.FromResult<CustomerDto?>(existing);
    }

    public Task<bool> DeleteAsync(string customerCode)
    {
        var existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(customerCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult(false);

        _customers.Remove(existing);
        auditLog.Record("Kinh doanh", "CRM", "Xóa khách hàng", $"{existing.CustomerCode} - {existing.CompanyName}");
        return Task.FromResult(true);
    }

    public Task<int> ImportAsync(IReadOnlyList<CustomerDto> items)
    {
        var importedCount = 0;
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

        if (importedCount > 0)
        {
            auditLog.Record("Kinh doanh", "CRM", "Import CSV", $"Đã nhập/cập nhật {importedCount} khách hàng.");
        }

        return Task.FromResult(importedCount);
    }
}

public class PurchasingService(IAuditLogService auditLog) : IPurchasingService
{
    private readonly List<SupplierDto> _suppliers =
    [
        new()
        {
            SupplierCode = "NCC-001",
            Name = "Công ty Kim loại Nhôm Việt",
            Category = "Phôi nhôm & Hợp kim",
            Phone = "02743888999",
            Email = "sales@nhomviet.vn",
            Rating = "A+"
        },
        new()
        {
            SupplierCode = "NCC-002",
            Name = "Tập đoàn Thép Đông Á",
            Category = "Thép tấm & Inox",
            Phone = "02837776666",
            Email = "b2b@thepdonga.vn",
            Rating = "A"
        }
    ];

    private readonly List<PurchaseOrderDto> _orders =
    [
        new()
        {
            PoCode = "PO-2026-001",
            SupplierName = "Công ty Kim loại Nhôm Việt",
            MaterialSummary = "Phôi nhôm 6061 (100 thanh 3m)",
            OrderDate = DateTime.Today.AddDays(-2),
            ExpectedDate = DateTime.Today.AddDays(3),
            TotalAmount = 42_000_000,
            Status = "Đã duyệt"
        },
        new()
        {
            PoCode = "PO-2026-002",
            SupplierName = "Tập đoàn Thép Đông Á",
            MaterialSummary = "Tấm Inox 304 dày 2mm (50 tấm)",
            OrderDate = DateTime.Today,
            ExpectedDate = DateTime.Today.AddDays(5),
            TotalAmount = 64_500_000,
            Status = "Chờ duyệt"
        }
    ];

    private int _nextSupplierNumber = 3;
    private int _nextPoNumber = 3;

    public Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync()
        => Task.FromResult<IReadOnlyList<SupplierDto>>(_suppliers.ToList());

    public Task<SupplierDto> CreateSupplierAsync(SupplierDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.SupplierCode))
        {
            dto.SupplierCode = $"NCC-{_nextSupplierNumber++:D3}";
        }

        _suppliers.Insert(0, dto);
        auditLog.Record("Mua hàng", "Nhà cung cấp", "Thêm NCC", $"{dto.SupplierCode} - {dto.Name}");
        return Task.FromResult(dto);
    }

    public Task<SupplierDto?> UpdateSupplierAsync(string supplierCode, SupplierDto dto)
    {
        var existing = _suppliers.FirstOrDefault(s => s.SupplierCode.Equals(supplierCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult<SupplierDto?>(null);

        existing.Name = dto.Name;
        existing.Category = dto.Category;
        existing.Phone = dto.Phone;
        existing.Email = dto.Email;
        existing.Rating = dto.Rating;

        auditLog.Record("Mua hàng", "Nhà cung cấp", "Sửa NCC", $"{existing.SupplierCode} - {existing.Name}");
        return Task.FromResult<SupplierDto?>(existing);
    }

    public Task<bool> DeleteSupplierAsync(string supplierCode)
    {
        var existing = _suppliers.FirstOrDefault(s => s.SupplierCode.Equals(supplierCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult(false);

        _suppliers.Remove(existing);
        auditLog.Record("Mua hàng", "Nhà cung cấp", "Xóa NCC", $"{existing.SupplierCode} - {existing.Name}");
        return Task.FromResult(true);
    }

    public Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync()
        => Task.FromResult<IReadOnlyList<PurchaseOrderDto>>(_orders.ToList());

    public Task<PurchaseOrderDto> CreateOrderAsync(PurchaseOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PoCode))
        {
            dto.PoCode = $"PO-2026-{_nextPoNumber++:D3}";
        }

        _orders.Insert(0, dto);
        auditLog.Record("Mua hàng", "Mua hàng", "Tạo đơn mua hàng", $"{dto.PoCode}: {dto.SupplierName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<PurchaseOrderDto?> UpdateOrderAsync(string poCode, PurchaseOrderDto dto)
    {
        var existing = _orders.FirstOrDefault(o => o.PoCode.Equals(poCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult<PurchaseOrderDto?>(null);

        existing.SupplierName = dto.SupplierName;
        existing.MaterialSummary = dto.MaterialSummary;
        existing.OrderDate = dto.OrderDate;
        existing.ExpectedDate = dto.ExpectedDate;
        existing.TotalAmount = dto.TotalAmount;
        existing.Status = dto.Status;

        auditLog.Record("Mua hàng", "Mua hàng", "Sửa đơn mua hàng", $"{existing.PoCode}: {existing.SupplierName} ({existing.Status})");
        return Task.FromResult<PurchaseOrderDto?>(existing);
    }

    public Task<bool> DeleteOrderAsync(string poCode)
    {
        var existing = _orders.FirstOrDefault(o => o.PoCode.Equals(poCode, StringComparison.OrdinalIgnoreCase));
        if (existing is null) return Task.FromResult(false);

        _orders.Remove(existing);
        auditLog.Record("Mua hàng", "Mua hàng", "Xóa đơn mua hàng", $"{existing.PoCode}: {existing.SupplierName}");
        return Task.FromResult(true);
    }
}
