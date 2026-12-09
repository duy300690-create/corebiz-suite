namespace CoreBiz.Shared.Contracts.Erp;

// =========================================================================
// MÔ HÌNH DỮ LIỆU ERP PHÂN PHỐI THỨC ĂN CHĂN NUÔI & THỦY SẢN (P0 → P3)
// Dữ liệu minh họa 100% giả lập phục vụ trình diễn tính năng
// =========================================================================

public class FeedSkuDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CategoryCode { get; set; } = "TA-TOM";
    public string Brand { get; set; } = "AquaPro";
    public string Species { get; set; } = "Tôm thẻ";
    public string Unit { get; set; } = "Bao";
    public string BaseUnitCode { get; set; } = "KG";
    public decimal WeightKgPerUnit { get; set; } = 25m;
    public string ContractNo { get; set; } = string.Empty;
    public string DetailInfo { get; set; } = string.Empty;
    public bool IsNonFeed { get; set; }
    public string PelletSize { get; set; } = "1.5mm";
    public decimal ProteinPercent { get; set; } = 40m;
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public int MinStockBags { get; set; } = 50;
    public bool IsActive { get; set; } = true;
}

public class FeedCustomerDto
{
    public string CustomerCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TaxCode { get; set; } = string.Empty;
    public string ContractNo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Group { get; set; } = "Đại lý";
    public string ZaloPhone { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string SalesRep { get; set; } = string.Empty;
    public string PriceTier { get; set; } = "Giá Đại lý C1";
    public decimal CreditLimit { get; set; }
    public decimal CurrentDebt { get; set; }
    public int CreditDays { get; set; } = 30;
    public int OverdueDays { get; set; }
    public List<string> PondCodes { get; set; } = [];
    public string AgingBucket => OverdueDays switch
    {
        <= 0 => "Trong hạn",
        <= 15 => "Quá hạn 1–15 ngày",
        <= 30 => "Quá hạn 16–30 ngày",
        <= 60 => "Quá hạn 31–60 ngày",
        _ => "Quá hạn >60 ngày"
    };
}

public class FeedWarehouseLotDto
{
    public string LotCode { get; set; } = string.Empty;
    public string WarehouseCode { get; set; } = "KHO-CHINH";
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal WeightKgPerUnit { get; set; } = 25m;
    public bool IsNonFeed { get; set; }
    public int QuantityBags { get; set; }
    public DateTime ManufactureDate { get; set; } = DateTime.Today.AddDays(-20);
    public DateTime ExpiryDate { get; set; } = DateTime.Today.AddDays(70);

    public decimal TotalTons => IsNonFeed ? 0m : Math.Round((QuantityBags * WeightKgPerUnit) / 1000m, 3);
    public int DaysRemaining => (ExpiryDate.Date - DateTime.Today).Days;
    public string DateLevel => DaysRemaining switch
    {
        < 15 => "Đỏ (<15 ngày)",
        <= 30 => "Vàng (15–30 ngày)",
        _ => "Xanh (>30 ngày)"
    };
}

public class FeedOrderLineDto
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int QuantityBags { get; set; }
    public decimal WeightKgPerUnit { get; set; } = 25m;
    public bool IsNonFeed { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DirectDiscountPerBag { get; set; }
    public bool IsGift { get; set; }

    public decimal Tons => IsNonFeed ? 0m : Math.Round((QuantityBags * WeightKgPerUnit) / 1000m, 3);
    public decimal LineTotal => IsGift ? 0m : QuantityBags * Math.Max(0m, UnitPrice - DirectDiscountPerBag);
}

public class FeedSalesOrderDto
{
    public string OrderCode { get; set; } = string.Empty;
    public string OrderType { get; set; } = "Bán từ kho";
    public DateTime OrderDate { get; set; } = DateTime.Today;
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string PondCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string WarehouseCode { get; set; } = "KHO-CHINH";
    public string VehiclePlate { get; set; } = string.Empty;
    public decimal FreightFee { get; set; }
    public bool HasFactoryInvoice { get; set; }
    public bool OverCreditLimit { get; set; }
    public string Status { get; set; } = "Đã duyệt";
    public string Note { get; set; } = string.Empty;
    public List<FeedOrderLineDto> Lines { get; set; } = [];

    public int TotalBags => Lines.Sum(x => x.QuantityBags);
    public decimal TotalFeedTons => Math.Round(Lines.Sum(x => x.Tons), 3);
    public decimal GrandTotal => Lines.Sum(x => x.LineTotal) + FreightFee;
}

public class CodCollectionDto
{
    public string CodCode { get; set; } = string.Empty;
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CollectorName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CollectedAt { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Tài xế đang giữ";
}

public class RebateProgressDto
{
    public string Brand { get; set; } = string.Empty;
    public decimal CurrentTons { get; set; }
    public decimal TargetTons { get; set; }
    public decimal CurrentRatePerKg { get; set; }
    public decimal NextRatePerKg { get; set; }
    public decimal InvoiceCostPerKg { get; set; }
    public decimal NetCostPerKg { get; set; }
    public decimal MissingTons => Math.Max(0m, TargetTons - CurrentTons);
    public decimal ProgressPercent => TargetTons <= 0 ? 0 : Math.Min(100m, Math.Round((CurrentTons / TargetTons) * 100m, 1));
    public decimal ExtraBonusIfHit => Math.Round(TargetTons * 1000m * (NextRatePerKg - CurrentRatePerKg), 0);
    public bool IsNearTarget => MissingTons > 0 && (MissingTons / Math.Max(1m, TargetTons)) <= 0.15m;
}

public class DispatchTripDto
{
    public string TripCode { get; set; } = string.Empty;
    public DateTime TripDate { get; set; } = DateTime.Today;
    public string VehicleType { get; set; } = "Xe tải 8 tấn";
    public string VehiclePlate { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public decimal CapacityTons { get; set; } = 8m;
    public decimal LoadedTons { get; set; }
    public string OrderCodes { get; set; } = string.Empty;
    public decimal FreightCost { get; set; }
    public decimal StevedoreRatePerTon { get; set; } = 35_000m;
    public bool HasEpod { get; set; }
    public string Status { get; set; } = "Đang giao";

    public decimal LoadPercent => CapacityTons <= 0 ? 0 : Math.Round((LoadedTons / CapacityTons) * 100m, 1);
    public bool IsOverloaded => LoadedTons > CapacityTons;
    public decimal StevedoreCost => Math.Round(LoadedTons * StevedoreRatePerTon, 0);
}

public class PondDiaryAlertDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string PondCode { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public int DaysOfCulture { get; set; }
    public string CurrentPellet { get; set; } = string.Empty;
    public string RecommendedPellet { get; set; } = string.Empty;
    public int EstimatedDaysLeft { get; set; }
    public string AlertMessage { get; set; } = string.Empty;
}

public class NetPnlRowDto
{
    public string DimensionName { get; set; } = string.Empty;
    public decimal TonsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal InvoiceCogs { get; set; }
    public decimal SupplierRebateAccrued { get; set; }
    public decimal CustomerRebateAccrued { get; set; }
    public decimal GiftAndFreightCost { get; set; }
    public decimal NetProfit => Revenue - InvoiceCogs + SupplierRebateAccrued - CustomerRebateAccrued - GiftAndFreightCost;
    public decimal NetMarginPercent => Revenue <= 0 ? 0 : Math.Round((NetProfit / Revenue) * 100m, 1);
}

public class PeriodLockStatusDto
{
    public bool IsLocked { get; set; } = true;
    public string LockedThroughPeriod { get; set; } = "2026-11";
    public string UpdatedBy { get; set; } = "Giám đốc";
    public DateTime UpdatedAt { get; set; } = DateTime.Today.AddDays(-1);
}

public class FeedDashboardDto
{
    public int TotalInventoryBags { get; set; }
    public decimal TotalInventoryTons { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public decimal CashAndBank { get; set; }
    public decimal PendingCodAmount { get; set; }
    public decimal MonthlyTonsSold { get; set; }
    public decimal MonthlyTonsTarget { get; set; } = 320m;
    public decimal TotalReceivableDebt { get; set; }
    public decimal OverdueDebtRed { get; set; }
    public int ExpiringSoonLots { get; set; }
    public int PendingApprovalsCount { get; set; }
    public PeriodLockStatusDto PeriodLock { get; set; } = new();
    public List<RebateProgressDto> BrandRebates { get; set; } = [];
    public List<NetPnlRowDto> NetPnlByCustomer { get; set; } = [];
    public List<PondDiaryAlertDto> PondAlerts { get; set; } = [];
}

public class RepackDamagedRequest
{
    public string SourceLotCode { get; set; } = string.Empty;
    public int DamagedBagsOut { get; set; }
    public int RecoveredBagsIn { get; set; }
    public string Note { get; set; } = string.Empty;
}

