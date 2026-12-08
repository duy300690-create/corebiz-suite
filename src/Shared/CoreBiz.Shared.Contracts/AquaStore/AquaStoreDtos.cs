namespace CoreBiz.Shared.Contracts.AquaStore;

public class AquaProductDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;       // Thức ăn Tôm, Thức ăn Cá, Khoáng & Dinh dưỡng
    public string Species { get; set; } = string.Empty;        // Tôm thẻ, Tôm sú, Cá tra/basa, Cá rô phi, Cá biển, Cua
    public string Stage { get; set; } = string.Empty;          // Số 0 / Ương giống, Tăng trưởng, Vỗ béo, Bổ sung
    public string Brand { get; set; } = string.Empty;          // CP, Cargill, Grobest, Uni-President, De Heus
    public int ProteinPercent { get; set; }                    // Độ đạm thô (%)
    public decimal MoistureMaxPercent { get; set; } = 11m;     // Độ ẩm tối đa (%)
    public string PelletSizeMm { get; set; } = string.Empty;   // Kích cỡ viên (mm)
    public string PackSpec { get; set; } = "Bao 25kg";
    public decimal WeightKgPerPack { get; set; } = 25m;
    public int ShelfLifeDays { get; set; } = 90;
    public decimal RetailPrice { get; set; }                   // Giá lẻ (1-9 bao)
    public decimal WholesalePrice { get; set; }                // Giá sỉ tham khảo (10-49 bao)
    public decimal DealerPrice { get; set; }                   // Giá đại lý (>=50 bao)
    public string Badge { get; set; } = string.Empty;
    public bool IsBestSeller { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ShortDesc { get; set; } = string.Empty;
    public string UsageNote { get; set; } = string.Empty;
    public List<FeedingGuideRow> FeedingGuides { get; set; } = [];
}

public class FeedingGuideRow
{
    public string WeightRange { get; set; } = string.Empty;
    public string FeedRatePercent { get; set; } = string.Empty;
    public string MealsPerDay { get; set; } = string.Empty;
    public string PelletNote { get; set; } = string.Empty;
}

public class AquaArticleDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ReadTime { get; set; } = "4 phút đọc";
    public string ImageUrl { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string PackSpec { get; set; } = string.Empty;
    public decimal WeightKgPerPack { get; set; } = 25m;
    public string ImageUrl { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal RetailPrice { get; set; }
    public decimal WholesalePrice { get; set; }
    public decimal DealerPrice { get; set; }

    public decimal AppliedUnitPrice => Quantity >= 50 ? DealerPrice : Quantity >= 10 ? WholesalePrice : RetailPrice;
    public string PriceTierLabel => Quantity >= 50 ? "Giá Đại lý (≥50 bao)" : Quantity >= 10 ? "Giá Sỉ (10–49 bao)" : "Giá Lẻ (1–9 bao)";
    public decimal TotalKg => Quantity * WeightKgPerPack;
    public decimal LineTotal => Quantity * AppliedUnitPrice;
    public decimal Savings => Math.Max(0m, (RetailPrice - AppliedUnitPrice) * Quantity);
}

public class AquaOrderDto
{
    public string OrderCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Tiền mặt khi nhận hàng";
    public string Note { get; set; } = string.Empty;
    public string Status { get; set; } = "Đã tiếp nhận";
    public List<CartItemDto> Items { get; set; } = [];
    public int TotalPacks => Items.Sum(i => i.Quantity);
    public decimal TotalKg => Items.Sum(i => i.TotalKg);
    public decimal TotalDiscount => Items.Sum(i => i.Savings);
    public decimal GrandTotal => Items.Sum(i => i.LineTotal);
}

public class WholesaleQuoteRequestDto
{
    public string QuoteCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string PondArea { get; set; } = string.Empty;
    public string TargetSpecies { get; set; } = "Tôm thẻ chân trắng";
    public decimal ExpectedTonsPerMonth { get; set; } = 10m;
    public string Note { get; set; } = string.Empty;
}

