namespace CoreBiz.Shared.Contracts.Erp;

public class TradeDossierItemDto
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = "Cái";
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}

public class TradeDossierDto
{
    public string DossierCode { get; set; } = string.Empty;
    public string DossierType { get; set; } = "Hồ sơ Bán hàng";
    public string Title { get; set; } = string.Empty;
    public string PartnerCode { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public string TaxCode { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; } = DateTime.Today;
    public DateTime? DeliveryDate { get; set; } = DateTime.Today.AddDays(7);
    public string PaymentTerm { get; set; } = "Thanh toán 50% khi ký, 50% khi giao hàng";
    public decimal VatPercent { get; set; } = 10;
    public string Status { get; set; } = "Nháp";
    public string Note { get; set; } = string.Empty;
    public List<TradeDossierItemDto> Items { get; set; } = [];

    public decimal SubTotal => Items.Sum(item => item.LineTotal);
    public decimal VatAmount => Math.Round(SubTotal * VatPercent / 100m, 0);
    public decimal GrandTotal => SubTotal + VatAmount;
}

public class InvoiceItemDto
{
    public string Sku { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = "Cái";
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Amount => Quantity * UnitPrice;
}

public class InvoiceDto
{
    public string InvoiceCode { get; set; } = string.Empty;
    public DateTime? InvoiceDate { get; set; } = DateTime.Today;
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerTaxCode { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Chuyển khoản";
    public decimal VatPercent { get; set; } = 10;
    public string Status { get; set; } = "Đã xuất hóa đơn";
    public string Note { get; set; } = string.Empty;
    public List<InvoiceItemDto> Items { get; set; } = [];

    public decimal SubTotal => Items.Sum(item => item.Amount);
    public decimal VatAmount => Math.Round(SubTotal * VatPercent / 100m, 0);
    public decimal TotalAmount => SubTotal + VatAmount;
}

