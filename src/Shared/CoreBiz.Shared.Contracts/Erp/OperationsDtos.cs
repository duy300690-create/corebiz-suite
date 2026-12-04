namespace CoreBiz.Shared.Contracts.Erp;

public class ProductionOrderDto
{
    public string OrderCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public DateTime? StartDate { get; set; } = DateTime.Today;
    public DateTime? DueDate { get; set; } = DateTime.Today.AddDays(7);
    public string Workshop { get; set; } = "Xưởng Cơ khí 1";
    public string Priority { get; set; } = "Bình thường";
    public string Status { get; set; } = "Đang lập kế hoạch";
}

public class SalesOrderDto
{
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string ProductSummary { get; set; } = string.Empty;
    public DateTime? OrderDate { get; set; } = DateTime.Today;
    public DateTime? DeliveryDate { get; set; } = DateTime.Today.AddDays(5);
    public decimal TotalAmount { get; set; }
    public string PaymentStatus { get; set; } = "Chưa thanh toán";
    public string Status { get; set; } = "Chờ xác nhận";
}

public class CustomerDto
{
    public string CustomerCode { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Segment { get; set; } = "Doanh nghiệp (B2B)";
    public decimal CreditLimit { get; set; } = 200_000_000;
    public string Note { get; set; } = string.Empty;
}

public class SupplierDto
{
    public string SupplierCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Nguyên vật liệu";
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rating { get; set; } = "A";
}

public class PurchaseOrderDto
{
    public string PoCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string MaterialSummary { get; set; } = string.Empty;
    public DateTime? OrderDate { get; set; } = DateTime.Today;
    public DateTime? ExpectedDate { get; set; } = DateTime.Today.AddDays(4);
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Chờ duyệt";
}
