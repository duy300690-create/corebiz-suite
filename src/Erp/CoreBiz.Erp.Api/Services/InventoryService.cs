using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class InventoryService(IAuditLogService auditLog) : IInventoryService
{
    private readonly object _sync = new();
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

    private int _nextTxNumber = 3;

    public Task<IReadOnlyList<WarehouseStockDto>> GetStocksAsync()
    {
        lock (_sync) { return Task.FromResult<IReadOnlyList<WarehouseStockDto>>(_stocks.ToList()); }
    }

    public Task<IReadOnlyList<StockTransactionDto>> GetTransactionsAsync()
    {
        lock (_sync) { return Task.FromResult<IReadOnlyList<StockTransactionDto>>(_transactions.ToList()); }
    }

    public Task<StockTransactionDto> CreateTransactionAsync(StockTransactionDto dto)
    {
        WarehouseStockDto stock;
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.TransactionCode))
            {
                var prefix = dto.Type == "Nhập kho" ? "NK" : "XK";
                dto.TransactionCode = $"{prefix}-2026-{_nextTxNumber++:D3}";
            }

            stock = ApplyStockDelta(dto.WarehouseName, dto.Sku, dto.ProductName, dto.Type, dto.Quantity, isReverse: false);
            if (string.IsNullOrWhiteSpace(dto.ProductName))
            {
                dto.ProductName = stock.ProductName;
            }

            _transactions.Insert(0, dto);
        }

        auditLog.Record("Thủ kho", "Kho vận", dto.Type, $"{dto.TransactionCode}: {dto.Type} {dto.Quantity} {stock.Unit} {stock.ProductName}");
        return Task.FromResult(dto);
    }

    public Task<StockTransactionDto?> UpdateTransactionAsync(string transactionCode, StockTransactionDto dto)
    {
        StockTransactionDto? existing;
        lock (_sync)
        {
            existing = _transactions.FirstOrDefault(t => t.TransactionCode.Equals(transactionCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<StockTransactionDto?>(null);

            // Hoàn lại số tồn cũ trước khi áp dụng số liệu mới
            ApplyStockDelta(existing.WarehouseName, existing.Sku, existing.ProductName, existing.Type, existing.Quantity, isReverse: true);

            existing.TransactionDate = dto.TransactionDate;
            existing.Type = dto.Type;
            existing.WarehouseName = dto.WarehouseName;
            existing.Sku = dto.Sku;
            existing.ProductName = dto.ProductName;
            existing.Quantity = dto.Quantity;
            existing.ReferenceCode = dto.ReferenceCode;
            existing.Note = dto.Note;

            var stock = ApplyStockDelta(existing.WarehouseName, existing.Sku, existing.ProductName, existing.Type, existing.Quantity, isReverse: false);
            if (string.IsNullOrWhiteSpace(existing.ProductName))
            {
                existing.ProductName = stock.ProductName;
            }
        }

        auditLog.Record("Thủ kho", "Kho vận", "Sửa phiếu kho", $"{existing.TransactionCode}: {existing.Type} {existing.Quantity} {existing.ProductName}");
        return Task.FromResult<StockTransactionDto?>(existing);
    }

    public Task<bool> DeleteTransactionAsync(string transactionCode)
    {
        StockTransactionDto? existing;
        lock (_sync)
        {
            existing = _transactions.FirstOrDefault(t => t.TransactionCode.Equals(transactionCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            // Hoàn lại tồn kho khi xóa phiếu
            ApplyStockDelta(existing.WarehouseName, existing.Sku, existing.ProductName, existing.Type, existing.Quantity, isReverse: true);
            _transactions.Remove(existing);
        }

        auditLog.Record("Thủ kho", "Kho vận", "Xóa phiếu kho", $"{existing.TransactionCode} ({existing.ProductName})");
        return Task.FromResult(true);
    }

    private WarehouseStockDto ApplyStockDelta(string warehouseName, string sku, string productName, string type, int quantity, bool isReverse)
    {
        var stock = _stocks.FirstOrDefault(s =>
            s.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase) &&
            s.WarehouseName.Equals(warehouseName, StringComparison.OrdinalIgnoreCase));

        if (stock is null)
        {
            stock = new WarehouseStockDto
            {
                WarehouseName = warehouseName,
                Sku = sku,
                ProductName = string.IsNullOrWhiteSpace(productName) ? sku : productName,
                Unit = "Cái",
                QuantityOnHand = 0,
                MinStockLevel = 20
            };
            _stocks.Add(stock);
        }

        var isImport = type == "Nhập kho";
        var effectiveAdd = isReverse ? !isImport : isImport;

        stock.QuantityOnHand = effectiveAdd
            ? stock.QuantityOnHand + quantity
            : Math.Max(0, stock.QuantityOnHand - quantity);
        stock.LastUpdated = DateTime.Now;
        return stock;
    }
}
