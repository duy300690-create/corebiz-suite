namespace CoreBiz.Shared.Contracts.Erp;

public class ProductDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Cơ khí chính xác";
    public string Unit { get; set; } = "Cái";
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public int MinStockLevel { get; set; } = 20;
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;
}

public class WarehouseStockDto
{
    public string WarehouseName { get; set; } = "Kho Tổng - Bình Dương";
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = "Cái";
    public int QuantityOnHand { get; set; }
    public int MinStockLevel { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}

public class StockTransactionDto
{
    public string TransactionCode { get; set; } = string.Empty;
    public DateTime? TransactionDate { get; set; } = DateTime.Today;
    public string Type { get; set; } = "Nhập kho";
    public string WarehouseName { get; set; } = "Kho Tổng - Bình Dương";
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}
