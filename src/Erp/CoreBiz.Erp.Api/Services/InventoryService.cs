using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class InventoryService(IAuditLogService auditLog) : IInventoryService
{
    private readonly List<WarehouseStockDto> _stocks =
    [
        new()
        {
            WarehouseName = "Kho Thành phẩm - Bình Dương",
            Sku = "SP-CNC-001",
            ProductName = "Linh kiện nhôm CNC A1",
            Unit = "Cái",
            QuantityOnHand = 320,
            MinStockLevel = 50,
            LastUpdated = DateTime.Now.AddHours(-2)
        },
        new()
        {
            WarehouseName = "Kho Thành phẩm - Bình Dương",
            Sku = "SP-ELC-002",
            ProductName = "Vỏ tủ điều khiển công nghiệp B2",
            Unit = "Bộ",
            QuantityOnHand = 14,
            MinStockLevel = 20,
            LastUpdated = DateTime.Now.AddHours(-5)
        },
        new()
        {
            WarehouseName = "Kho Nguyên vật liệu - Xưởng 1",
            Sku = "SP-RAW-003",
            ProductName = "Phôi nhôm hợp kim 6061 (Thanh 3m)",
            Unit = "Thanh",
            QuantityOnHand = 28,
            MinStockLevel = 40,
            LastUpdated = DateTime.Now.AddDays(-1)
        },
        new()
        {
            WarehouseName = "Kho Thành phẩm - Bình Dương",
            Sku = "SP-STL-004",
            ProductName = "Khung gá thép không gỉ C5",
            Unit = "Cái",
            QuantityOnHand = 65,
            MinStockLevel = 15,
            LastUpdated = DateTime.Now.AddHours(-8)
        }
    ];

    private readonly List<StockTransactionDto> _transactions =
    [
        new()
        {
            TransactionCode = "NK-2026-001",
            TransactionDate = DateTime.Today.AddDays(-2),
            Type = "Nhập kho",
            WarehouseName = "Kho Thành phẩm - Bình Dương",
            Sku = "SP-CNC-001",
            ProductName = "Linh kiện nhôm CNC A1",
            Quantity = 200,
            ReferenceCode = "LSX-2026-001",
            Note = "Nhập thành phẩm đợt 1"
        },
        new()
        {
            TransactionCode = "XK-2026-002",
            TransactionDate = DateTime.Today.AddDays(-1),
            Type = "Xuất kho",
            WarehouseName = "Kho Thành phẩm - Bình Dương",
            Sku = "SP-ELC-002",
            ProductName = "Vỏ tủ điều khiển công nghiệp B2",
            Quantity = 10,
            ReferenceCode = "DH-2026-001",
            Note = "Giao cho Công ty Cơ điện Miền Nam"
        }
    ];

    public Task<IReadOnlyList<WarehouseStockDto>> GetStocksAsync()
        => Task.FromResult<IReadOnlyList<WarehouseStockDto>>(_stocks.ToList());

    public Task<IReadOnlyList<StockTransactionDto>> GetTransactionsAsync()
        => Task.FromResult<IReadOnlyList<StockTransactionDto>>(_transactions.ToList());

    public Task<StockTransactionDto> CreateTransactionAsync(StockTransactionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TransactionCode))
        {
            var prefix = dto.Type == "Nhập kho" ? "NK" : "XK";
            dto.TransactionCode = $"{prefix}-2026-{_transactions.Count + 1:D3}";
        }

        var stock = _stocks.FirstOrDefault(s =>
            s.Sku.Equals(dto.Sku, StringComparison.OrdinalIgnoreCase) &&
            s.WarehouseName.Equals(dto.WarehouseName, StringComparison.OrdinalIgnoreCase));

        if (stock is null)
        {
            stock = new WarehouseStockDto
            {
                WarehouseName = dto.WarehouseName,
                Sku = dto.Sku,
                ProductName = string.IsNullOrWhiteSpace(dto.ProductName) ? dto.Sku : dto.ProductName,
                Unit = "Cái",
                QuantityOnHand = 0,
                MinStockLevel = 20
            };
            _stocks.Add(stock);
        }

        if (string.IsNullOrWhiteSpace(dto.ProductName))
        {
            dto.ProductName = stock.ProductName;
        }

        if (dto.Type == "Nhập kho")
        {
            stock.QuantityOnHand += dto.Quantity;
        }
        else
        {
            stock.QuantityOnHand = Math.Max(0, stock.QuantityOnHand - dto.Quantity);
        }
        stock.LastUpdated = DateTime.Now;

        _transactions.Insert(0, dto);
        auditLog.Record("Thủ kho", "Kho vận", dto.Type, $"{dto.TransactionCode}: {dto.Type} {dto.Quantity} {stock.Unit} {stock.ProductName}");
        return Task.FromResult(dto);
    }
}
