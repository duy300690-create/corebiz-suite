using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class ProductionService(IAuditLogService auditLog) : IProductionService
{
    private readonly object _sync = new();
    private readonly List<ProductionOrderDto> _orders =
    [
        new()
        {
            OrderCode = "LSX-2026-001",
            ProductName = "Linh kiện nhôm CNC A1",
            PlannedQuantity = 500,
            CompletedQuantity = 380,
            StartDate = DateTime.Today.AddDays(-4),
            DueDate = DateTime.Today.AddDays(3),
            Workshop = "Xưởng Cơ khí 1",
            Priority = "Cao",
            Status = "Đang sản xuất"
        },
        new()
        {
            OrderCode = "LSX-2026-002",
            ProductName = "Vỏ tủ điều khiển công nghiệp B2",
            PlannedQuantity = 200,
            CompletedQuantity = 60,
            StartDate = DateTime.Today.AddDays(-1),
            DueDate = DateTime.Today.AddDays(9),
            Workshop = "Xưởng Lắp ráp",
            Priority = "Bình thường",
            Status = "Đang sản xuất"
        },
        new()
        {
            OrderCode = "LSX-2026-003",
            ProductName = "Khung gá thép không gỉ C5",
            PlannedQuantity = 120,
            CompletedQuantity = 0,
            StartDate = DateTime.Today.AddDays(1),
            DueDate = DateTime.Today.AddDays(12),
            Workshop = "Xưởng Hàn & Hoàn thiện",
            Priority = "Khẩn cấp",
            Status = "Đang lập kế hoạch"
        }
    ];

    private int _nextOrderNumber = 4;

    public Task<IReadOnlyList<ProductionOrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<ProductionOrderDto>>(_orders.ToList()); }
    }

    public Task<ProductionOrderDto> CreateAsync(ProductionOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.OrderCode))
            {
                dto.OrderCode = $"LSX-2026-{_nextOrderNumber++:D3}";
            }

            _orders.Insert(0, dto);
        }

        auditLog.Record("Quản đốc", "Sản xuất", "Tạo lệnh sản xuất", $"{dto.OrderCode}: {dto.ProductName} (SL: {dto.PlannedQuantity})");
        return Task.FromResult(dto);
    }

    public Task<ProductionOrderDto?> UpdateAsync(string orderCode, ProductionOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ProductionOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<ProductionOrderDto?>(null);

            existing.ProductName = dto.ProductName;
            existing.PlannedQuantity = dto.PlannedQuantity;
            existing.CompletedQuantity = dto.CompletedQuantity;
            existing.StartDate = dto.StartDate;
            existing.DueDate = dto.DueDate;
            existing.Workshop = dto.Workshop;
            existing.Priority = dto.Priority;
            existing.Status = dto.Status;
        }

        auditLog.Record("Quản đốc", "Sản xuất", "Cập nhật lệnh sản xuất", $"{existing.OrderCode}: {existing.CompletedQuantity}/{existing.PlannedQuantity} ({existing.Status})");
        return Task.FromResult<ProductionOrderDto?>(existing);
    }

    public Task<bool> DeleteAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ProductionOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _orders.Remove(existing);
        }

        auditLog.Record("Quản đốc", "Sản xuất", "Xóa lệnh sản xuất", $"{existing.OrderCode}: {existing.ProductName}");
        return Task.FromResult(true);
    }

    public Task<int> DeleteByProductNameAsync(string productName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(productName)) return Task.FromResult(0);

        int removed;
        lock (_sync)
        {
            removed = _orders.RemoveAll(o => o.ProductName.Equals(productName, StringComparison.OrdinalIgnoreCase));
        }

        if (removed > 0)
        {
            auditLog.Record("Quản đốc", "Sản xuất", "Xóa đồng bộ theo sản phẩm", $"Đã xóa {removed} lệnh sản xuất của sản phẩm {productName}");
        }

        return Task.FromResult(removed);
    }
}
