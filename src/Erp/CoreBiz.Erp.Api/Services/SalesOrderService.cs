using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class SalesOrderService(IAuditLogService auditLog, IInvoiceService invoiceService) : ISalesOrderService
{
    private readonly object _sync = new();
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

    public Task<IReadOnlyList<SalesOrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<SalesOrderDto>>(_orders.ToList());
        }
    }

    public Task<SalesOrderDto> CreateAsync(SalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.OrderCode))
            {
                dto.OrderCode = $"DH-2026-{_nextOrderNumber++:D3}";
            }

            _orders.Insert(0, dto);
        }

        auditLog.Record("Kinh doanh", "Bán hàng", "Tạo đơn bán hàng", $"{dto.OrderCode}: {dto.CustomerName} - {dto.TotalAmount:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<SalesOrderDto?> UpdateAsync(string orderCode, SalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SalesOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<SalesOrderDto?>(null);

            existing.CustomerName = dto.CustomerName;
            existing.ProductSummary = dto.ProductSummary;
            existing.OrderDate = dto.OrderDate;
            existing.DeliveryDate = dto.DeliveryDate;
            existing.TotalAmount = dto.TotalAmount;
            existing.PaymentStatus = dto.PaymentStatus;
            existing.Status = dto.Status;
        }

        auditLog.Record("Kinh doanh", "Bán hàng", "Sửa đơn bán hàng", $"{existing.OrderCode}: {existing.CustomerName} ({existing.Status})");
        return Task.FromResult<SalesOrderDto?>(existing);
    }

    public async Task<bool> DeleteAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SalesOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _orders.Remove(existing);
        }

        await invoiceService.DeleteByOrderCodeAsync(existing.OrderCode, cancellationToken);
        auditLog.Record("Kinh doanh", "Bán hàng", "Xóa đơn bán hàng", $"{existing.OrderCode}: {existing.CustomerName}");
        return true;
    }

    public async Task<int> DeleteByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(customerName)) return 0;

        List<string> removedOrderCodes;
        lock (_sync)
        {
            var matched = _orders
                .Where(o => o.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            removedOrderCodes = matched.Select(o => o.OrderCode).ToList();
            foreach (var order in matched)
            {
                _orders.Remove(order);
            }
        }

        foreach (var code in removedOrderCodes)
        {
            await invoiceService.DeleteByOrderCodeAsync(code, cancellationToken);
        }

        if (removedOrderCodes.Count > 0)
        {
            auditLog.Record("Kinh doanh", "Bán hàng", "Xóa đồng bộ theo khách hàng", $"Đã xóa {removedOrderCodes.Count} đơn bán hàng của {customerName}");
        }

        return removedOrderCodes.Count;
    }
}

