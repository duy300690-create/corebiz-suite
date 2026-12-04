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

    public Task<IReadOnlyList<SalesOrderDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<SalesOrderDto>>(_orders.ToList());

    public Task<SalesOrderDto> CreateAsync(SalesOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.OrderCode))
        {
            dto.OrderCode = $"DH-2026-{_orders.Count + 1:D3}";
        }

        _orders.Insert(0, dto);
        auditLog.Record("Kinh doanh", "Bán hàng", "Tạo đơn bán hàng", $"{dto.OrderCode}: {dto.CustomerName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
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

    public Task<IReadOnlyList<CustomerDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<CustomerDto>>(_customers.ToList());

    public Task<CustomerDto> CreateAsync(CustomerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerCode))
        {
            dto.CustomerCode = $"KH-{_customers.Count + 1:D3}";
        }

        _customers.Insert(0, dto);
        auditLog.Record("Kinh doanh", "CRM", "Thêm khách hàng", $"{dto.CustomerCode} - {dto.CompanyName}");
        return Task.FromResult(dto);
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

    public Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync()
        => Task.FromResult<IReadOnlyList<SupplierDto>>(_suppliers.ToList());

    public Task<IReadOnlyList<PurchaseOrderDto>> GetOrdersAsync()
        => Task.FromResult<IReadOnlyList<PurchaseOrderDto>>(_orders.ToList());

    public Task<PurchaseOrderDto> CreateOrderAsync(PurchaseOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PoCode))
        {
            dto.PoCode = $"PO-2026-{_orders.Count + 1:D3}";
        }

        _orders.Insert(0, dto);
        auditLog.Record("Mua hàng", "Mua hàng", "Tạo đơn mua hàng", $"{dto.PoCode}: {dto.SupplierName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
    }
}
