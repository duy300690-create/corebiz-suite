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
