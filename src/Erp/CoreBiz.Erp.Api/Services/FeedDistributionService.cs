using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

/// <summary>
/// Dịch vụ mô phỏng đầy đủ 4 tầng P0 → P3 cho ERP phân phối Thức ăn Chăn nuôi & Thủy sản (dữ liệu giả lập trong RAM).
/// </summary>
public class FeedDistributionService(
    IAuditLogService auditLog,
    IServiceProvider serviceProvider,
    ILogger<FeedDistributionService> logger) : IFeedDistributionService
{
    private readonly object _sync = new();

    private PeriodLockStatusDto _periodLock = CreateInitialPeriodLock();
    private readonly List<FeedSkuDto> _skus = CreateInitialSkus();
    private readonly List<FeedCustomerDto> _customers = CreateInitialCustomers();
    private readonly List<FeedWarehouseLotDto> _lots = CreateInitialLots();
    private readonly List<FeedSalesOrderDto> _orders = CreateInitialOrders();
    private readonly List<CodCollectionDto> _cods = CreateInitialCods();
    private readonly List<DispatchTripDto> _trips = CreateInitialTrips();

    private int _nextOrderNum = 103;
    private int _nextCodNum = 3;
    private int _nextTripNum = 3;

    public void ResetData()
    {
        lock (_sync)
        {
            _periodLock = CreateInitialPeriodLock();

            _skus.Clear();
            _skus.AddRange(CreateInitialSkus());

            _customers.Clear();
            _customers.AddRange(CreateInitialCustomers());

            _lots.Clear();
            _lots.AddRange(CreateInitialLots());

            _orders.Clear();
            _orders.AddRange(CreateInitialOrders());

            _cods.Clear();
            _cods.AddRange(CreateInitialCods());

            _trips.Clear();
            _trips.AddRange(CreateInitialTrips());

            _nextOrderNum = 103;
            _nextCodNum = 3;
            _nextTripNum = 3;
        }
    }

    private static PeriodLockStatusDto CreateInitialPeriodLock() => new()
    {
        IsLocked = true,
        LockedThroughPeriod = "2026-11",
        UpdatedBy = "Giám đốc (Demo)",
        UpdatedAt = DateTime.Today.AddDays(-2)
    };

    private static List<FeedSkuDto> CreateInitialSkus() =>
    [
        new() { Sku = "AQP-TOM-901-25", Name = "Cám Tôm Thẻ Số 1 Siêu Đạm 42%", Brand = "AquaPro", Species = "Tôm thẻ", Unit = "Bao", WeightKgPerUnit = 25m, IsNonFeed = false, PelletSize = "1.2mm", ProteinPercent = 42m, CostPrice = 540_000m, SalePrice = 615_000m, MinStockBags = 80 },
        new() { Sku = "AQP-TOM-902-25", Name = "Cám Tôm Thẻ Số 2 Tăng Trọng 40%", Brand = "AquaPro", Species = "Tôm thẻ", Unit = "Bao", WeightKgPerUnit = 25m, IsNonFeed = false, PelletSize = "1.8mm", ProteinPercent = 40m, CostPrice = 515_000m, SalePrice = 585_000m, MinStockBags = 100 },
        new() { Sku = "VNG-CA-305-25", Name = "Cám Cá Tra Nổi 30% Đạm", Brand = "VinaGrow", Species = "Cá tra", Unit = "Bao", WeightKgPerUnit = 25m, IsNonFeed = false, PelletSize = "4.0mm", ProteinPercent = 30m, CostPrice = 295_000m, SalePrice = 340_000m, MinStockBags = 120 },
        new() { Sku = "BIO-HEO-102-40", Name = "Cám Heo Thịt Siêu Nạc Bao 40kg", Brand = "BioFeed", Species = "Heo thịt", Unit = "Bao", WeightKgPerUnit = 40m, IsNonFeed = false, PelletSize = "3.5mm", ProteinPercent = 18m, CostPrice = 490_000m, SalePrice = 555_000m, MinStockBags = 60 },
        new() { Sku = "OCM-BIO-MEN-01", Name = "Men Vi Sinh Xử Lý Đáy Ao (Phi-cám)", Brand = "OceanMax", Species = "Thuốc/Vi sinh", Unit = "Gói", WeightKgPerUnit = 1m, IsNonFeed = true, PelletSize = "Bột hòa tan", ProteinPercent = 0m, CostPrice = 115_000m, SalePrice = 165_000m, MinStockBags = 40 }
    ];

    private static List<FeedCustomerDto> CreateInitialCustomers() =>
    [
        new() { CustomerCode = "DL-001", Name = "Đại lý Thủy sản Minh Phát (Demo)", Group = "Đại lý", ZaloPhone = "0900 111 001", Route = "Tuyến Ven Biển Đông", SalesRep = "Nguyễn Minh Tùng", PriceTier = "Giá Đại lý C1", CreditLimit = 450_000_000m, CurrentDebt = 385_000_000m, CreditDays = 30, OverdueDays = 0, PondCodes = [] },
        new() { CustomerCode = "TR-002", Name = "Trại Tôm Công Nghệ An Hòa (Demo)", Group = "Trại nuôi", ZaloPhone = "0900 111 002", Route = "Tuyến Kênh Xáng", SalesRep = "Trần Hoàng Nam", PriceTier = "Giá Trại Lớn", CreditLimit = 300_000_000m, CurrentDebt = 328_000_000m, CreditDays = 45, OverdueDays = 18, PondCodes = ["VU1-AO1", "VU1-AO2", "VU1-AO3"] },
        new() { CustomerCode = "TR-003", Name = "Trại Cá Tra Hưng Thịnh (Demo)", Group = "Trại nuôi", ZaloPhone = "0900 111 003", Route = "Tuyến Sông Tiền", SalesRep = "Nguyễn Minh Tùng", PriceTier = "Giá Trại Lớn", CreditLimit = 500_000_000m, CurrentDebt = 210_000_000m, CreditDays = 30, OverdueDays = 42, PondCodes = ["VU2-AO1", "VU2-AO2"] },
        new() { CustomerCode = "HL-004", Name = "Hộ nuôi Thanh Bình (Demo)", Group = "Hộ lẻ", ZaloPhone = "0900 111 004", Route = "Tuyến Ven Biển Đông", SalesRep = "Lê Thị Hạnh", PriceTier = "Giá Hộ lẻ", CreditLimit = 50_000_000m, CurrentDebt = 18_500_000m, CreditDays = 15, OverdueDays = 0, PondCodes = ["AO-NHA"] }
    ];

    private static List<FeedWarehouseLotDto> CreateInitialLots() =>
    [
        new() { LotCode = "LOT-AQP-2610A", WarehouseCode = "KHO-CHINH", Sku = "AQP-TOM-901-25", ProductName = "Cám Tôm Thẻ Số 1 Siêu Đạm 42%", WeightKgPerUnit = 25m, QuantityBags = 140, ManufactureDate = DateTime.Today.AddDays(-78), ExpiryDate = DateTime.Today.AddDays(12) },
        new() { LotCode = "LOT-AQP-2611B", WarehouseCode = "KHO-CHINH", Sku = "AQP-TOM-902-25", ProductName = "Cám Tôm Thẻ Số 2 Tăng Trọng 40%", WeightKgPerUnit = 25m, QuantityBags = 320, ManufactureDate = DateTime.Today.AddDays(-65), ExpiryDate = DateTime.Today.AddDays(25) },
        new() { LotCode = "LOT-VNG-2612A", WarehouseCode = "KHO-CHINH", Sku = "VNG-CA-305-25", ProductName = "Cám Cá Tra Nổi 30% Đạm", WeightKgPerUnit = 25m, QuantityBags = 560, ManufactureDate = DateTime.Today.AddDays(-18), ExpiryDate = DateTime.Today.AddDays(102) },
        new() { LotCode = "LOT-BIO-2611C", WarehouseCode = "KHO-CHINH", Sku = "BIO-HEO-102-40", ProductName = "Cám Heo Thịt Siêu Nạc Bao 40kg", WeightKgPerUnit = 40m, QuantityBags = 180, ManufactureDate = DateTime.Today.AddDays(-25), ExpiryDate = DateTime.Today.AddDays(65) },
        new() { LotCode = "LOT-OCM-2610M", WarehouseCode = "KHO-CHINH", Sku = "OCM-BIO-MEN-01", ProductName = "Men Vi Sinh Xử Lý Đáy Ao (Phi-cám)", WeightKgPerUnit = 1m, IsNonFeed = true, QuantityBags = 120, ManufactureDate = DateTime.Today.AddDays(-30), ExpiryDate = DateTime.Today.AddDays(330) },
        new() { LotCode = "LOT-LOI-RACH01", WarehouseCode = "KHO-LOI", Sku = "AQP-TOM-902-25", ProductName = "Cám Tôm Thẻ Số 2 (Dồn bao rách thanh lý)", WeightKgPerUnit = 25m, QuantityBags = 12, ManufactureDate = DateTime.Today.AddDays(-50), ExpiryDate = DateTime.Today.AddDays(40) }
    ];

    private static List<FeedSalesOrderDto> CreateInitialOrders() =>
    [
        new()
        {
            OrderCode = "DH-2026-101",
            OrderType = "Bán từ kho",
            OrderDate = DateTime.Today.AddDays(-2),
            CustomerCode = "DL-001",
            CustomerName = "Đại lý Thủy sản Minh Phát (Demo)",
            WarehouseCode = "KHO-CHINH",
            VehiclePlate = "65C-001.23",
            FreightFee = 1_500_000m,
            Status = "Hoàn tất",
            Note = "Mua 100 bao tặng 2 bao khuyến mãi vụ mới",
            Lines =
            [
                new() { Sku = "AQP-TOM-901-25", ProductName = "Cám Tôm Thẻ Số 1 Siêu Đạm 42%", QuantityBags = 100, WeightKgPerUnit = 25m, UnitPrice = 615_000m, DirectDiscountPerBag = 10_000m, IsGift = false },
                new() { Sku = "AQP-TOM-901-25", ProductName = "Cám Tôm Thẻ Số 1 Siêu Đạm 42% (Hàng tặng)", QuantityBags = 2, WeightKgPerUnit = 25m, UnitPrice = 0m, IsGift = true }
            ]
        },
        new()
        {
            OrderCode = "GT-2026-205",
            OrderType = "Giao thẳng 3 bên",
            OrderDate = DateTime.Today.AddDays(-1),
            CustomerCode = "TR-003",
            CustomerName = "Trại Cá Tra Hưng Thịnh (Demo)",
            PondCode = "VU2-AO1",
            SupplierName = "Nhà máy VinaGrow (Demo)",
            WarehouseCode = "KHO-THANG",
            VehiclePlate = "66C-008.99",
            FreightFee = 0m,
            HasFactoryInvoice = true,
            Status = "Đang giao",
            Note = "Chuyến 15 tấn giao thẳng nhà máy về trại (tồn kho công ty = 0)",
            Lines =
            [
                new() { Sku = "VNG-CA-305-25", ProductName = "Cám Cá Tra Nổi 30% Đạm", QuantityBags = 600, WeightKgPerUnit = 25m, UnitPrice = 340_000m, DirectDiscountPerBag = 8_000m }
            ]
        },
        new()
        {
            OrderCode = "DH-2026-102",
            OrderType = "Bán từ kho",
            OrderDate = DateTime.Today,
            CustomerCode = "TR-002",
            CustomerName = "Trại Tôm Công Nghệ An Hòa (Demo)",
            PondCode = "VU1-AO2",
            WarehouseCode = "KHO-CHINH",
            VehiclePlate = "65C-004.56",
            FreightFee = -600_000m,
            OverCreditLimit = true,
            Status = "Chờ duyệt vượt hạn mức",
            Note = "Khách tự đánh xe lấy (trừ hỗ trợ 600k) • Nợ mới vượt trần 300tr",
            Lines =
            [
                new() { Sku = "AQP-TOM-902-25", ProductName = "Cám Tôm Thẻ Số 2 Tăng Trọng 40%", QuantityBags = 120, WeightKgPerUnit = 25m, UnitPrice = 585_000m, DirectDiscountPerBag = 5_000m }
            ]
        }
    ];

    private static List<CodCollectionDto> CreateInitialCods() =>
    [
        new() { CodCode = "COD-2026-01", OrderCode = "DH-2026-101", CustomerName = "Đại lý Thủy sản Minh Phát (Demo)", CollectorName = "Tài xế Phạm Văn Hùng", Amount = 45_000_000m, CollectedAt = DateTime.Now.AddHours(-5), Status = "Tài xế đang giữ" },
        new() { CodCode = "COD-2026-02", OrderCode = "DH-2026-098", CustomerName = "Hộ nuôi Thanh Bình (Demo)", CollectorName = "Sale Lê Thị Hạnh", Amount = 18_500_000m, CollectedAt = DateTime.Now.AddDays(-1), Status = "Thủ quỹ đã xác nhận" }
    ];

    private static List<DispatchTripDto> CreateInitialTrips() =>
    [
        new() { TripCode = "XE-2026-01", TripDate = DateTime.Today, VehicleType = "Xe tải 8 tấn", VehiclePlate = "65C-001.23", DriverName = "Phạm Văn Hùng", Route = "Tuyến Ven Biển Đông", CapacityTons = 8.0m, LoadedTons = 7.5m, OrderCodes = "DH-2026-101, DH-2026-104", FreightCost = 2_400_000m, StevedoreRatePerTon = 35_000m, HasEpod = true, Status = "Hoàn tất" },
        new() { TripCode = "GHE-2026-02", TripDate = DateTime.Today, VehicleType = "Ghe sà lan 25 tấn", VehiclePlate = "SG-0099-DEMO", DriverName = "Nguyễn Văn Tám", Route = "Tuyến Sông Tiền", CapacityTons = 25.0m, LoadedTons = 21.5m, OrderCodes = "GT-2026-205, DH-2026-105", FreightCost = 5_200_000m, StevedoreRatePerTon = 35_000m, HasEpod = false, Status = "Đang giao" }
    ];

    public Task<FeedDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var mainLots = _lots.Where(l => l.WarehouseCode == "KHO-CHINH").ToList();
            var totalBags = mainLots.Sum(l => l.QuantityBags);
            var totalTons = Math.Round(mainLots.Sum(l => l.TotalTons), 2);
            var totalValue = mainLots.Sum(l =>
            {
                var sku = _skus.FirstOrDefault(s => s.Sku == l.Sku);
                return l.QuantityBags * (sku?.CostPrice ?? 400_000m);
            });

            var pendingCod = _cods.Where(c => c.Status == "Tài xế đang giữ").Sum(c => c.Amount);
            var totalDebt = _customers.Sum(c => c.CurrentDebt);
            var overdueRed = _customers.Where(c => c.OverdueDays > 15).Sum(c => c.CurrentDebt);
            var expiringSoon = mainLots.Count(l => l.DaysRemaining <= 30);
            var pendingApprovals = _orders.Count(o => o.Status == "Chờ duyệt vượt hạn mức");
            var monthlyTons = 248.5m + _orders.Sum(o => o.TotalFeedTons);

            var rebates = new List<RebateProgressDto>
            {
                new() { Brand = "AquaPro", CurrentTons = 188m, TargetTons = 200m, CurrentRatePerKg = 300m, NextRatePerKg = 450m, InvoiceCostPerKg = 21_600m, NetCostPerKg = 20_450m },
                new() { Brand = "VinaGrow", CurrentTons = 112m, TargetTons = 150m, CurrentRatePerKg = 200m, NextRatePerKg = 320m, InvoiceCostPerKg = 11_800m, NetCostPerKg = 11_150m },
                new() { Brand = "BioFeed", CurrentTons = 74m, TargetTons = 80m, CurrentRatePerKg = 250m, NextRatePerKg = 380m, InvoiceCostPerKg = 12_250m, NetCostPerKg = 11_520m }
            };

            var pnl = new List<NetPnlRowDto>
            {
                new() { DimensionName = "Đại lý Thủy sản Minh Phát (Demo)", TonsSold = 92.5m, Revenue = 2_120_000_000m, InvoiceCogs = 1_960_000_000m, SupplierRebateAccrued = 68_000_000m, CustomerRebateAccrued = 42_000_000m, GiftAndFreightCost = 18_500_000m },
                new() { DimensionName = "Trại Cá Tra Hưng Thịnh (Demo)", TonsSold = 115.0m, Revenue = 1_540_000_000m, InvoiceCogs = 1_430_000_000m, SupplierRebateAccrued = 54_000_000m, CustomerRebateAccrued = 36_000_000m, GiftAndFreightCost = 22_000_000m },
                new() { DimensionName = "Trại Tôm Công Nghệ An Hòa (Demo)", TonsSold = 48.0m, Revenue = 1_110_000_000m, InvoiceCogs = 1_065_000_000m, SupplierRebateAccrued = 24_000_000m, CustomerRebateAccrued = 58_000_000m, GiftAndFreightCost = 26_000_000m }
            };

            var alerts = new List<PondDiaryAlertDto>
            {
                new() { CustomerName = "Trại Tôm Công Nghệ An Hòa (Demo)", PondCode = "VU1-AO1", Species = "Tôm thẻ", DaysOfCulture = 28, CurrentPellet = "1.2mm (Số 1)", RecommendedPellet = "1.8mm (Số 2)", EstimatedDaysLeft = 2, AlertMessage = "Sắp hết cám trong 2 ngày • Đến lịch chuyển cỡ viên số 2" },
                new() { CustomerName = "Trại Cá Tra Hưng Thịnh (Demo)", PondCode = "VU2-AO1", Species = "Cá tra", DaysOfCulture = 62, CurrentPellet = "3.0mm", RecommendedPellet = "4.0mm", EstimatedDaysLeft = 3, AlertMessage = "Dự kiến hết cám sau 3 ngày • Gợi ý lên đơn 10 tấn" }
            };

            return Task.FromResult(new FeedDashboardDto
            {
                TotalInventoryBags = totalBags,
                TotalInventoryTons = totalTons,
                TotalInventoryValue = totalValue,
                CashAndBank = 685_000_000m,
                PendingCodAmount = pendingCod,
                MonthlyTonsSold = monthlyTons,
                MonthlyTonsTarget = 320m,
                TotalReceivableDebt = totalDebt,
                OverdueDebtRed = overdueRed,
                ExpiringSoonLots = expiringSoon,
                PendingApprovalsCount = pendingApprovals,
                PeriodLock = _periodLock,
                BrandRebates = rebates,
                NetPnlByCustomer = pnl,
                PondAlerts = alerts
            });
        }
    }

    public Task<PeriodLockStatusDto> TogglePeriodLockAsync(string actor, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            _periodLock.IsLocked = !_periodLock.IsLocked;
            _periodLock.UpdatedBy = actor;
            _periodLock.UpdatedAt = DateTime.Now;
        }

        auditLog.Record(actor, "Khóa kỳ kế toán", _periodLock.IsLocked ? "Khóa sổ kỳ" : "Mở khóa sổ kỳ", $"Kỳ {_periodLock.LockedThroughPeriod}");
        return Task.FromResult(_periodLock);
    }

    public Task<IReadOnlyList<FeedSkuDto>> GetSkusAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<FeedSkuDto>>(_skus.ToList()); }
    }

    public Task<FeedSkuDto> CreateSkuAsync(FeedSkuDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.Sku))
                dto.Sku = $"{dto.Brand.ToUpperInvariant()[..Math.Min(3, dto.Brand.Length)]}-SKU-{_skus.Count + 1:D3}";
            _skus.Insert(0, dto);
        }

        auditLog.Record("Admin", "Mặt hàng", "Thêm mặt hàng", $"{dto.Sku} ({dto.WeightKgPerUnit}kg/{dto.Unit})");
        return Task.FromResult(dto);
    }

    public Task<FeedSkuDto?> UpdateSkuAsync(string sku, FeedSkuDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        FeedSkuDto? existing;
        lock (_sync)
        {
            existing = _skus.FirstOrDefault(s => s.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<FeedSkuDto?>(null);

            existing.Name = dto.Name;
            existing.Brand = dto.Brand;
            existing.Species = dto.Species;
            existing.Unit = dto.Unit;
            existing.WeightKgPerUnit = dto.WeightKgPerUnit;
            existing.IsNonFeed = dto.IsNonFeed;
            existing.PelletSize = dto.PelletSize;
            existing.ProteinPercent = dto.ProteinPercent;
            existing.CostPrice = dto.CostPrice;
            existing.SalePrice = dto.SalePrice;
            existing.MinStockBags = dto.MinStockBags;
        }

        return Task.FromResult<FeedSkuDto?>(existing);
    }

    public async Task<bool> DeleteSkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        FeedSkuDto? existing;
        int removedLots;
        List<string> removedOrderCodes = [];

        lock (_sync)
        {
            existing = _skus.FirstOrDefault(s => s.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _skus.Remove(existing);
            removedLots = _lots.RemoveAll(l => l.Sku.Equals(existing.Sku, StringComparison.OrdinalIgnoreCase));

            foreach (var order in _orders)
            {
                order.Lines.RemoveAll(line => line.Sku.Equals(existing.Sku, StringComparison.OrdinalIgnoreCase));
            }

            var emptyOrders = _orders.Where(o => o.Lines.Count == 0).ToList();
            foreach (var emptyOrder in emptyOrders)
            {
                _orders.Remove(emptyOrder);
                removedOrderCodes.Add(emptyOrder.OrderCode);
                CleanupOrderChildrenLocked(emptyOrder.OrderCode);
            }
        }

        await CascadeDeleteSmeInvoicesForOrdersAsync(removedOrderCodes, cancellationToken);
        logger.LogInformation("Đã xóa SKU {Sku} và cascade {RemovedLots} lô kho, {RemovedOrders} đơn hàng trống.", existing.Sku, removedLots, removedOrderCodes.Count);
        auditLog.Record("Admin", "Mặt hàng", "Xóa mặt hàng", $"{existing.Sku} (đã xóa đồng bộ {removedLots} lô kho, {removedOrderCodes.Count} đơn hàng)");
        return true;
    }

    public Task<IReadOnlyList<FeedCustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<FeedCustomerDto>>(_customers.ToList()); }
    }

    public Task<FeedCustomerDto> CreateCustomerAsync(FeedCustomerDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var prefix = dto.Group == "Trại nuôi" ? "TR" : dto.Group == "Hộ lẻ" ? "HL" : "DL";
            if (string.IsNullOrWhiteSpace(dto.CustomerCode))
                dto.CustomerCode = $"{prefix}-{_customers.Count + 1:D3}";
            _customers.Insert(0, dto);
        }

        auditLog.Record("Kế toán", "Khách hàng", "Thêm khách hàng", $"{dto.CustomerCode} - {dto.Name} (Hạn mức: {dto.CreditLimit:N0}đ)");
        return Task.FromResult(dto);
    }

    public Task<FeedCustomerDto?> UpdateCustomerAsync(string customerCode, FeedCustomerDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        FeedCustomerDto? existing;
        lock (_sync)
        {
            existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(customerCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<FeedCustomerDto?>(null);

            existing.Name = dto.Name;
            existing.Group = dto.Group;
            existing.ZaloPhone = dto.ZaloPhone;
            existing.Route = dto.Route;
            existing.PriceTier = dto.PriceTier;
            existing.CreditLimit = dto.CreditLimit;
            existing.CurrentDebt = dto.CurrentDebt;
            existing.OverdueDays = dto.OverdueDays;
        }

        return Task.FromResult<FeedCustomerDto?>(existing);
    }

    public async Task<bool> DeleteCustomerAsync(string customerCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        FeedCustomerDto? existing;
        List<string> removedOrderCodes;
        int removedCods;

        lock (_sync)
        {
            existing = _customers.FirstOrDefault(c => c.CustomerCode.Equals(customerCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _customers.Remove(existing);

            var customerOrders = _orders
                .Where(o => o.CustomerCode.Equals(existing.CustomerCode, StringComparison.OrdinalIgnoreCase))
                .ToList();
            removedOrderCodes = customerOrders.Select(o => o.OrderCode).ToList();

            foreach (var order in customerOrders)
            {
                _orders.Remove(order);
                CleanupOrderChildrenLocked(order.OrderCode);
            }

            removedCods = _cods.RemoveAll(c => c.CustomerName.Equals(existing.Name, StringComparison.OrdinalIgnoreCase));
        }

        await CascadeDeleteSmeInvoicesForOrdersAsync(removedOrderCodes, cancellationToken);
        var smeService = serviceProvider.GetService<ISmeTradeService>();
        if (smeService is not null)
        {
            await smeService.XoaHoaDonTheoChungTuHoacDoiTacAsync(null, existing.CustomerCode, existing.Name, cancellationToken);
        }

        logger.LogInformation("Đã xóa khách hàng {CustomerCode} và cascade {OrderCount} đơn hàng, {CodCount} phiếu COD.", existing.CustomerCode, removedOrderCodes.Count, removedCods);
        auditLog.Record("Kế toán", "Khách hàng", "Xóa khách hàng", $"{existing.CustomerCode} - {existing.Name} (đã xóa đồng bộ {removedOrderCodes.Count} đơn hàng)");
        return true;
    }

    public Task<IReadOnlyList<FeedWarehouseLotDto>> GetWarehouseLotsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<FeedWarehouseLotDto>>(
                _lots.OrderBy(l => l.WarehouseCode).ThenBy(l => l.ExpiryDate).ToList());
        }
    }

    public Task<FeedWarehouseLotDto> CreateLotAsync(FeedWarehouseLotDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.LotCode))
                dto.LotCode = $"LO-{DateTime.Now:yyMMdd}-{_lots.Count + 1:D2}";
            var sku = _skus.FirstOrDefault(s => s.Sku.Equals(dto.Sku, StringComparison.OrdinalIgnoreCase));
            if (sku is not null)
            {
                dto.ProductName = sku.Name;
                dto.WeightKgPerUnit = sku.WeightKgPerUnit;
                dto.IsNonFeed = sku.IsNonFeed;
            }
            _lots.Insert(0, dto);
        }

        return Task.FromResult(dto);
    }

    public Task<FeedWarehouseLotDto?> UpdateLotAsync(string lotCode, FeedWarehouseLotDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _lots.FirstOrDefault(l => l.LotCode.Equals(lotCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<FeedWarehouseLotDto?>(null);

            existing.WarehouseCode = dto.WarehouseCode;
            existing.QuantityBags = dto.QuantityBags;
            existing.ManufactureDate = dto.ManufactureDate;
            existing.ExpiryDate = dto.ExpiryDate;
            return Task.FromResult<FeedWarehouseLotDto?>(existing);
        }
    }

    public Task<bool> DeleteLotAsync(string lotCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _lots.FirstOrDefault(l => l.LotCode.Equals(lotCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);
            _lots.Remove(existing);
            return Task.FromResult(true);
        }
    }

    public Task<int> DeleteLotsByPrefixAsync(string lotCodePrefix, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(lotCodePrefix)) return Task.FromResult(0);

        lock (_sync)
        {
            var removed = _lots.RemoveAll(l => l.LotCode.StartsWith(lotCodePrefix, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(removed);
        }
    }

    public Task<bool> RepackDamagedBagsAsync(RepackDamagedRequest req, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var source = _lots.FirstOrDefault(l => l.LotCode.Equals(req.SourceLotCode, StringComparison.OrdinalIgnoreCase));
            if (source is null || req.DamagedBagsOut <= 0 || source.QuantityBags < req.DamagedBagsOut)
                return Task.FromResult(false);

            source.QuantityBags -= req.DamagedBagsOut;
            var lossKg = Math.Max(0m, (req.DamagedBagsOut - req.RecoveredBagsIn) * source.WeightKgPerUnit);

            var errLot = _lots.FirstOrDefault(l => l.WarehouseCode == "KHO-LOI" && l.Sku == source.Sku);
            if (errLot is not null)
            {
                errLot.QuantityBags += req.RecoveredBagsIn;
            }
            else
            {
                _lots.Add(new FeedWarehouseLotDto
                {
                    LotCode = $"LOT-LOI-{DateTime.Now:HHmm}",
                    WarehouseCode = "KHO-LOI",
                    Sku = source.Sku,
                    ProductName = $"{source.ProductName} (Dồn bao rách)",
                    WeightKgPerUnit = source.WeightKgPerUnit,
                    IsNonFeed = source.IsNonFeed,
                    QuantityBags = req.RecoveredBagsIn,
                    ManufactureDate = source.ManufactureDate,
                    ExpiryDate = source.ExpiryDate
                });
            }

            auditLog.Record("Thủ kho", "Kho Lỗi & Hao hụt", "Dồn bao rách", $"Xuất {req.DamagedBagsOut} bao {source.Sku} → dồn {req.RecoveredBagsIn} bao KHO-LOI (hao hụt {lossKg:N0} kg)");
            return Task.FromResult(true);
        }
    }

    public Task<IReadOnlyList<FeedSalesOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<FeedSalesOrderDto>>(_orders.ToList()); }
    }

    public Task<FeedSalesOrderDto> CreateOrderAsync(FeedSalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var prefix = dto.OrderType == "Giao thẳng 3 bên" ? "GT" : dto.OrderType.StartsWith("Đổi") ? "TH" : "DH";
            dto.OrderCode = $"{prefix}-2026-{_nextOrderNum++:D3}";
            dto.WarehouseCode = dto.OrderType == "Giao thẳng 3 bên" ? "KHO-THANG" : "KHO-CHINH";

            var cust = _customers.FirstOrDefault(c => c.CustomerCode.Equals(dto.CustomerCode, StringComparison.OrdinalIgnoreCase));
            if (cust is not null)
            {
                dto.CustomerName = cust.Name;
                var projectedDebt = cust.CurrentDebt + dto.GrandTotal;
                dto.OverCreditLimit = projectedDebt > cust.CreditLimit;
                dto.Status = dto.OverCreditLimit ? "Chờ duyệt vượt hạn mức" : "Đã duyệt";
                if (!dto.OverCreditLimit)
                {
                    cust.CurrentDebt = projectedDebt;
                }
            }

            // Trừ tồn kho theo FEFO nếu bán từ kho chính
            if (dto.WarehouseCode == "KHO-CHINH" && !dto.OverCreditLimit)
            {
                foreach (var line in dto.Lines)
                {
                    var remaining = line.QuantityBags;
                    var matchingLots = _lots
                        .Where(l => l.WarehouseCode == "KHO-CHINH" && l.Sku == line.Sku && l.QuantityBags > 0)
                        .OrderBy(l => l.ExpiryDate)
                        .ToList();
                    foreach (var lot in matchingLots)
                    {
                        if (remaining <= 0) break;
                        var deduct = Math.Min(lot.QuantityBags, remaining);
                        lot.QuantityBags -= deduct;
                        remaining -= deduct;
                    }
                }
            }

            _orders.Insert(0, dto);
        }

        auditLog.Record("Kế toán bán hàng", dto.OrderType, "Lập chứng từ", $"{dto.OrderCode} - {dto.CustomerName}: {dto.TotalBags} bao ({dto.TotalFeedTons:N2} tấn) - {dto.GrandTotal:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<FeedSalesOrderDto?> UpdateOrderAsync(string orderCode, FeedSalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<FeedSalesOrderDto?>(null);

            existing.VehiclePlate = dto.VehiclePlate;
            existing.PondCode = dto.PondCode;
            existing.FreightFee = dto.FreightFee;
            existing.Status = dto.Status;
            existing.Note = dto.Note;
            return Task.FromResult<FeedSalesOrderDto?>(existing);
        }
    }

    public async Task<bool> DeleteOrderAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        FeedSalesOrderDto? existing;
        lock (_sync)
        {
            existing = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _orders.Remove(existing);
            CleanupOrderChildrenLocked(existing.OrderCode);
        }

        await CascadeDeleteSmeInvoicesForOrdersAsync([existing.OrderCode], cancellationToken);
        auditLog.Record("Kế toán bán hàng", existing.OrderType, "Xóa đơn hàng", $"{existing.OrderCode} - {existing.CustomerName}");
        return true;
    }

    public Task<FeedSalesOrderDto?> ApproveOrderAsync(string orderCode, bool approved, string note, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        FeedSalesOrderDto? order;
        lock (_sync)
        {
            order = _orders.FirstOrDefault(o => o.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));
            if (order is null) return Task.FromResult<FeedSalesOrderDto?>(null);

            order.Status = approved ? "Đã duyệt" : "Từ chối";
            if (!string.IsNullOrWhiteSpace(note)) order.Note = $"{order.Note} | GĐ: {note}";
            if (approved)
            {
                var cust = _customers.FirstOrDefault(c => c.CustomerCode == order.CustomerCode);
                if (cust is not null) cust.CurrentDebt += order.GrandTotal;
            }
        }

        auditLog.Record("Giám đốc", "Phê duyệt 1 chạm", approved ? "Duyệt vượt hạn mức" : "Từ chối đơn", $"{order.OrderCode} - {order.CustomerName}");
        return Task.FromResult<FeedSalesOrderDto?>(order);
    }

    public Task<IReadOnlyList<CodCollectionDto>> GetCodCollectionsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<CodCollectionDto>>(_cods.ToList()); }
    }

    public Task<CodCollectionDto> CreateCodAsync(CodCollectionDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            dto.CodCode = $"COD-2026-{_nextCodNum++:D2}";
            dto.CollectedAt = DateTime.Now;
            dto.Status = "Tài xế đang giữ";
            _cods.Insert(0, dto);

            var cust = _customers.FirstOrDefault(c => c.Name.Equals(dto.CustomerName, StringComparison.OrdinalIgnoreCase));
            if (cust is not null) cust.CurrentDebt = Math.Max(0m, cust.CurrentDebt - dto.Amount);
        }

        auditLog.Record(dto.CollectorName, "Thu hộ COD", "Bước 1: Báo đã thu tại trại", $"{dto.CodCode}: {dto.Amount:N0} đ ({dto.CustomerName})");
        return Task.FromResult(dto);
    }

    public Task<CodCollectionDto?> UpdateCodAsync(string codCode, CodCollectionDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _cods.FirstOrDefault(c => c.CodCode.Equals(codCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<CodCollectionDto?>(null);

            existing.OrderCode = dto.OrderCode;
            existing.CustomerName = dto.CustomerName;
            existing.CollectorName = dto.CollectorName;
            existing.Amount = dto.Amount;
            existing.Status = dto.Status;
            return Task.FromResult<CodCollectionDto?>(existing);
        }
    }

    public Task<bool> DeleteCodAsync(string codCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _cods.FirstOrDefault(c => c.CodCode.Equals(codCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);
            _cods.Remove(existing);
            return Task.FromResult(true);
        }
    }

    public Task<CodCollectionDto?> ConfirmCodReceiptAsync(string codCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        CodCollectionDto? cod;
        lock (_sync)
        {
            cod = _cods.FirstOrDefault(c => c.CodCode.Equals(codCode, StringComparison.OrdinalIgnoreCase));
            if (cod is null) return Task.FromResult<CodCollectionDto?>(null);
            cod.Status = "Thủ quỹ đã xác nhận";
        }

        auditLog.Record("Thủ quỹ", "Thu hộ COD", "Bước 2: Xác nhận nộp quỹ", $"{cod.CodCode}: {cod.Amount:N0} đ từ {cod.CollectorName}");
        return Task.FromResult<CodCollectionDto?>(cod);
    }

    public Task<IReadOnlyList<DispatchTripDto>> GetDispatchTripsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<DispatchTripDto>>(_trips.ToList()); }
    }

    public Task<DispatchTripDto> CreateDispatchTripAsync(DispatchTripDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var prefix = dto.VehicleType.Contains("Ghe", StringComparison.OrdinalIgnoreCase) ? "GHE" : "XE";
            dto.TripCode = $"{prefix}-2026-{_nextTripNum++:D2}";
            _trips.Insert(0, dto);
        }

        auditLog.Record("Điều vận", "Ghép tải trọng xe", "Lập lệnh điều xe", $"{dto.TripCode} ({dto.VehiclePlate}): {dto.LoadedTons}/{dto.CapacityTons} tấn");
        return Task.FromResult(dto);
    }

    public Task<DispatchTripDto?> UpdateDispatchTripAsync(string tripCode, DispatchTripDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _trips.FirstOrDefault(t => t.TripCode.Equals(tripCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<DispatchTripDto?>(null);

            existing.VehicleType = dto.VehicleType;
            existing.VehiclePlate = dto.VehiclePlate;
            existing.DriverName = dto.DriverName;
            existing.Route = dto.Route;
            existing.CapacityTons = dto.CapacityTons;
            existing.LoadedTons = dto.LoadedTons;
            existing.OrderCodes = dto.OrderCodes;
            existing.FreightCost = dto.FreightCost;
            return Task.FromResult<DispatchTripDto?>(existing);
        }
    }

    public Task<bool> DeleteDispatchTripAsync(string tripCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var existing = _trips.FirstOrDefault(t => t.TripCode.Equals(tripCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);
            _trips.Remove(existing);
            return Task.FromResult(true);
        }
    }

    public Task<DispatchTripDto?> ConfirmEpodAsync(string tripCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        DispatchTripDto? trip;
        lock (_sync)
        {
            trip = _trips.FirstOrDefault(t => t.TripCode.Equals(tripCode, StringComparison.OrdinalIgnoreCase));
            if (trip is null) return Task.FromResult<DispatchTripDto?>(null);
            trip.HasEpod = true;
            trip.Status = "Hoàn tất";
        }

        auditLog.Record("Tài xế", "e-POD", "Xác nhận giao hàng điện tử", $"{trip.TripCode} - {trip.Route}");
        return Task.FromResult<DispatchTripDto?>(trip);
    }

    private void CleanupOrderChildrenLocked(string orderCode)
    {
        _cods.RemoveAll(c => c.OrderCode.Equals(orderCode, StringComparison.OrdinalIgnoreCase));

        foreach (var trip in _trips)
        {
            if (string.IsNullOrWhiteSpace(trip.OrderCodes)) continue;
            var remainingCodes = trip.OrderCodes
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(c => !c.Equals(orderCode, StringComparison.OrdinalIgnoreCase))
                .ToList();
            trip.OrderCodes = string.Join(", ", remainingCodes);
        }
    }

    private async Task CascadeDeleteSmeInvoicesForOrdersAsync(IEnumerable<string> orderCodes, CancellationToken cancellationToken)
    {
        var smeService = serviceProvider.GetService<ISmeTradeService>();
        if (smeService is null) return;

        foreach (var code in orderCodes)
        {
            await smeService.XoaHoaDonTheoChungTuHoacDoiTacAsync(code, null, null, cancellationToken);
        }
    }
}

