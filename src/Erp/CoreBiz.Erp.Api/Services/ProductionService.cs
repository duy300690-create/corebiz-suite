using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class ProductionService(IAuditLogService auditLog) : IProductionService
{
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

    public Task<IReadOnlyList<ProductionOrderDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<ProductionOrderDto>>(_orders.ToList());

    public Task<ProductionOrderDto> CreateAsync(ProductionOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.OrderCode))
        {
            dto.OrderCode = $"LSX-2026-{_orders.Count + 1:D3}";
        }

        _orders.Insert(0, dto);
        auditLog.Record("Quản đốc", "Sản xuất", "Tạo lệnh sản xuất", $"{dto.OrderCode}: {dto.ProductName} (SL: {dto.PlannedQuantity})");
        return Task.FromResult(dto);
    }
}
