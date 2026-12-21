using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Data.Entities;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Services;

public class EfFeedDistributionService(
    ErpDbContext db,
    IAuditLogService auditLog,
    ILogger<EfFeedDistributionService> logger) : IFeedDistributionService
{
    public async Task<FeedDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var mainLots = await db.LoTonKho
            .AsNoTracking()
            .Where(l => l.MaKho == "KHO-CHINH")
            .ToListAsync(cancellationToken);

        var skuPrices = await db.SanPhamThucAn
            .AsNoTracking()
            .Where(s => s.DangHoatDong)
            .ToDictionaryAsync(s => s.MaSanPham, s => s.GiaVon, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var customers = await db.KhachHangPhanPhoi.AsNoTracking().ToListAsync(cancellationToken);
        var orders = await db.DonBanHang.AsNoTracking().Where(o => o.TrangThai != "Đã xóa").ToListAsync(cancellationToken);
        var activeOrderCodes = orders.Select(o => o.MaDonHang).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var orderLines = (await db.ChiTietDonBanHang.AsNoTracking().ToListAsync(cancellationToken))
            .Where(ln => activeOrderCodes.Contains(ln.MaDonHang))
            .ToList();
        var cods = await db.PhieuThuHoCod.AsNoTracking().Where(c => c.TrangThai != "Đã xóa").ToListAsync(cancellationToken);
        var lockEntity = await db.KhoaKyKeToan.AsNoTracking().FirstOrDefaultAsync(cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var totalBags = mainLots.Sum(l => l.SoLuongBao);
        var totalTons = Math.Round(mainLots.Sum(l => l.LaPhiCam ? 0m : (l.SoLuongBao * l.TrongLuongKg) / 1000m), 2);
        var totalValue = mainLots.Sum(l => l.SoLuongBao * (skuPrices.TryGetValue(l.MaSanPham, out var cp) ? cp : 400_000m));
        var pendingCod = cods.Where(c => c.TrangThai == "Tài xế đang giữ").Sum(c => c.SoTien);
        var totalDebt = customers.Sum(c => c.CongNoHienTai);
        var overdueRed = customers.Where(c => c.SoNgayQuaHan > 15).Sum(c => c.CongNoHienTai);
        var expiringSoon = mainLots.Count(l => (l.HanSuDung.DayNumber - today.DayNumber) <= 30);
        var pendingApprovals = orders.Count(o => o.TrangThai == "Chờ duyệt vượt hạn mức");
        var monthlyTons = 248.5m + orderLines.Sum(ln => ln.LaPhiCam ? 0m : Math.Round((ln.SoLuongBao * ln.TrongLuongKg) / 1000m, 3));

        return new FeedDashboardDto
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
            PeriodLock = lockEntity is null
                ? new PeriodLockStatusDto()
                : new PeriodLockStatusDto
                {
                    IsLocked = lockEntity.DaKhoaSo,
                    LockedThroughPeriod = lockEntity.KhoaDenKy,
                    UpdatedBy = lockEntity.NguoiCapNhat,
                    UpdatedAt = lockEntity.ThoiGianCapNhat.LocalDateTime
                },
            BrandRebates =
            [
                new() { Brand = "AquaPro", CurrentTons = 188m, TargetTons = 200m, CurrentRatePerKg = 300m, NextRatePerKg = 450m, InvoiceCostPerKg = 21_600m, NetCostPerKg = 20_450m },
                new() { Brand = "VinaGrow", CurrentTons = 112m, TargetTons = 150m, CurrentRatePerKg = 200m, NextRatePerKg = 320m, InvoiceCostPerKg = 11_800m, NetCostPerKg = 11_150m },
                new() { Brand = "BioFeed", CurrentTons = 74m, TargetTons = 80m, CurrentRatePerKg = 250m, NextRatePerKg = 380m, InvoiceCostPerKg = 12_250m, NetCostPerKg = 11_520m }
            ],
            NetPnlByCustomer =
            [
                new() { DimensionName = "Đại lý Thủy sản Minh Phát (Demo)", TonsSold = 92.5m, Revenue = 2_120_000_000m, InvoiceCogs = 1_960_000_000m, SupplierRebateAccrued = 68_000_000m, CustomerRebateAccrued = 42_000_000m, GiftAndFreightCost = 18_500_000m },
                new() { DimensionName = "Trại Cá Tra Hưng Thịnh (Demo)", TonsSold = 115.0m, Revenue = 1_540_000_000m, InvoiceCogs = 1_430_000_000m, SupplierRebateAccrued = 54_000_000m, CustomerRebateAccrued = 36_000_000m, GiftAndFreightCost = 22_000_000m },
                new() { DimensionName = "Trại Tôm Công Nghệ An Hòa (Demo)", TonsSold = 48.0m, Revenue = 1_110_000_000m, InvoiceCogs = 1_065_000_000m, SupplierRebateAccrued = 24_000_000m, CustomerRebateAccrued = 58_000_000m, GiftAndFreightCost = 26_000_000m }
            ],
            PondAlerts =
            [
                new() { CustomerName = "Trại Tôm Công Nghệ An Hòa (Demo)", PondCode = "VU1-AO1", Species = "Tôm thẻ", DaysOfCulture = 28, CurrentPellet = "1.2mm (Số 1)", RecommendedPellet = "1.8mm (Số 2)", EstimatedDaysLeft = 2, AlertMessage = "Sắp hết cám trong 2 ngày • Đến lịch chuyển cỡ viên số 2" },
                new() { CustomerName = "Trại Cá Tra Hưng Thịnh (Demo)", PondCode = "VU2-AO1", Species = "Cá tra", DaysOfCulture = 62, CurrentPellet = "3.0mm", RecommendedPellet = "4.0mm", EstimatedDaysLeft = 3, AlertMessage = "Dự kiến hết cám sau 3 ngày • Gợi ý lên đơn 10 tấn" }
            ]
        };
    }

    public async Task<PeriodLockStatusDto> TogglePeriodLockAsync(string actor, CancellationToken cancellationToken = default)
    {
        var entity = await db.KhoaKyKeToan.FirstOrDefaultAsync(cancellationToken);
        if (entity is null)
        {
            entity = new KhoaKyKeToanEntity { DaKhoaSo = true, KhoaDenKy = "2026-11" };
            db.KhoaKyKeToan.Add(entity);
        }

        entity.DaKhoaSo = !entity.DaKhoaSo;
        entity.NguoiCapNhat = actor;
        entity.ThoiGianCapNhat = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        auditLog.Record(actor, "Khóa kỳ kế toán", entity.DaKhoaSo ? "Khóa sổ kỳ" : "Mở khóa sổ kỳ", $"Kỳ {entity.KhoaDenKy}");
        return new PeriodLockStatusDto
        {
            IsLocked = entity.DaKhoaSo,
            LockedThroughPeriod = entity.KhoaDenKy,
            UpdatedBy = entity.NguoiCapNhat,
            UpdatedAt = entity.ThoiGianCapNhat.LocalDateTime
        };
    }

    public async Task<IReadOnlyList<FeedSkuDto>> GetSkusAsync(CancellationToken cancellationToken = default)
    {
        return await db.SanPhamThucAn.AsNoTracking()
            .Where(s => s.DangHoatDong)
            .OrderBy(x => x.MaSanPham)
            .Select(s => ToSkuDto(s))
            .ToListAsync(cancellationToken);
    }

    public async Task<FeedSkuDto> CreateSkuAsync(FeedSkuDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Sku))
        {
            var count = await db.SanPhamThucAn.CountAsync(cancellationToken);
            var prefix = string.IsNullOrWhiteSpace(dto.Brand) ? "SKU" : dto.Brand.ToUpperInvariant()[..Math.Min(3, dto.Brand.Length)];
            dto.Sku = $"{prefix}-SKU-{count + 1:D3}";
        }

        var entity = new SanPhamThucAnEntity
        {
            MaSanPham = dto.Sku.Trim().ToUpperInvariant(),
            TenSanPham = dto.Name,
            MaLoai = dto.CategoryCode,
            ThuongHieu = dto.Brand,
            DoiTuongNuoi = dto.Species,
            DonViTinh = dto.Unit,
            MaDvtCoSo = dto.BaseUnitCode,
            TrongLuongKg = dto.WeightKgPerUnit,
            SoHopDong = dto.ContractNo,
            ThongTinChiTiet = dto.DetailInfo,
            LaPhiCam = dto.IsNonFeed,
            CoVien = dto.PelletSize,
            DoDamPhanTram = dto.ProteinPercent,
            GiaVon = dto.CostPrice,
            GiaBan = dto.SalePrice,
            TonToiThieuBao = dto.MinStockBags,
            DangHoatDong = dto.IsActive
        };

        db.SanPhamThucAn.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Admin", "Mặt hàng", "Thêm mặt hàng", $"{entity.MaSanPham} ({entity.TrongLuongKg}kg/{entity.DonViTinh})");
        return ToSkuDto(entity);
    }

    public async Task<FeedSkuDto?> UpdateSkuAsync(string sku, FeedSkuDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.SanPhamThucAn.FirstOrDefaultAsync(s => s.MaSanPham == sku && s.DangHoatDong, cancellationToken);
        if (existing is null) return null;

        var thayDoiGiaHoacDvt = existing.GiaBan != dto.SalePrice
            || existing.GiaVon != dto.CostPrice
            || existing.TrongLuongKg != dto.WeightKgPerUnit
            || !string.Equals(existing.DonViTinh, dto.Unit, StringComparison.OrdinalIgnoreCase);

        if (thayDoiGiaHoacDvt)
        {
            // SCD Type 2: Không đè lên bản giá cũ — chuyển dòng cũ thành bản lịch sử và INSERT 1 dòng mới
            var giaBanCu = existing.GiaBan;
            var giaVonCu = existing.GiaVon;
            var quyCachCu = $"{existing.TrongLuongKg:0.###}kg/{existing.DonViTinh}";

            await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

            existing.DangHoatDong = false;
            existing.LaBanLichSu = true;
            await db.SaveChangesAsync(cancellationToken);

            var phienBanMoi = new SanPhamThucAnEntity
            {
                MaSanPham = existing.MaSanPham,
                TenSanPham = dto.Name,
                MaLoai = string.IsNullOrWhiteSpace(dto.CategoryCode) ? existing.MaLoai : dto.CategoryCode,
                ThuongHieu = dto.Brand,
                DoiTuongNuoi = dto.Species,
                DonViTinh = dto.Unit,
                MaDvtCoSo = string.IsNullOrWhiteSpace(dto.BaseUnitCode) ? existing.MaDvtCoSo : dto.BaseUnitCode,
                TrongLuongKg = dto.WeightKgPerUnit,
                SoHopDong = string.IsNullOrWhiteSpace(dto.ContractNo) ? existing.SoHopDong : dto.ContractNo,
                ThongTinChiTiet = string.IsNullOrWhiteSpace(dto.DetailInfo) ? existing.ThongTinChiTiet : dto.DetailInfo,
                LaPhiCam = dto.IsNonFeed,
                CoVien = dto.PelletSize,
                DoDamPhanTram = dto.ProteinPercent,
                GiaVon = dto.CostPrice,
                GiaBan = dto.SalePrice,
                TonToiThieuBao = dto.MinStockBags,
                DangHoatDong = true,
                LaBanLichSu = false,
                NgayHieuLuc = DateTimeOffset.UtcNow
            };

            db.SanPhamThucAn.Add(phienBanMoi);
            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            auditLog.Record("Admin", "Mặt hàng", "Tạo phiên bản giá mới",
                $"{existing.MaSanPham}: Giá bán {giaBanCu:N0} → {dto.SalePrice:N0} VND | Giá vốn {giaVonCu:N0} → {dto.CostPrice:N0} VND | Quy cách {quyCachCu} → {dto.WeightKgPerUnit:0.###}kg/{dto.Unit}");
            return ToSkuDto(phienBanMoi);
        }

        existing.TenSanPham = dto.Name;
        existing.ThuongHieu = dto.Brand;
        existing.DoiTuongNuoi = dto.Species;
        existing.LaPhiCam = dto.IsNonFeed;
        existing.CoVien = dto.PelletSize;
        existing.DoDamPhanTram = dto.ProteinPercent;
        existing.TonToiThieuBao = dto.MinStockBags;

        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Admin", "Mặt hàng", "Cập nhật thông tin mặt hàng", $"{existing.MaSanPham} - {existing.TenSanPham}");
        return ToSkuDto(existing);
    }

    public async Task<KetQuaThaoTac> DeleteSkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var existing = await db.SanPhamThucAn.FirstOrDefaultAsync(s => s.MaSanPham == sku && s.DangHoatDong, cancellationToken);
        if (existing is null)
            return KetQuaThaoTac.Loi($"Không tìm thấy sản phẩm '{sku}' hoặc sản phẩm đã bị xóa.");

        var lyDo = new List<string>();

        var lots = await db.LoTonKho.AsNoTracking()
            .Where(l => l.MaSanPham == existing.MaSanPham)
            .Select(l => l.SoLuongBao)
            .ToListAsync(cancellationToken);
        if (lots.Count > 0)
            lyDo.Add($"{lots.Count} lô tồn kho (tổng {lots.Sum()} bao)");

        var activeOrders = db.DonBanHang.AsNoTracking().Where(o => o.TrangThai != "Đã xóa").Select(o => o.MaDonHang);
        var soDonBan = await db.ChiTietDonBanHang.AsNoTracking()
            .Where(ln => ln.MaSanPham == existing.MaSanPham && activeOrders.Contains(ln.MaDonHang))
            .Select(ln => ln.MaDonHang)
            .Distinct()
            .CountAsync(cancellationToken);
        if (soDonBan > 0)
            lyDo.Add($"{soDonBan} đơn bán hàng đã đặt");

        var activeReceipts = db.PhieuNhapKho.AsNoTracking().Where(p => p.TrangThaiKho != "Đã xóa").Select(p => p.MaPhieuNhap);
        var soPhieuNhap = await db.ChiTietPhieuNhapKho.AsNoTracking()
            .Where(ct => ct.MaSanPham == existing.MaSanPham && activeReceipts.Contains(ct.MaPhieuNhap))
            .Select(ct => ct.MaPhieuNhap)
            .Distinct()
            .CountAsync(cancellationToken);
        if (soPhieuNhap > 0)
            lyDo.Add($"{soPhieuNhap} phiếu nhập kho");

        if (lyDo.Count > 0)
            return KetQuaThaoTac.Loi($"Không thể xóa sản phẩm '{existing.TenSanPham}' ({existing.MaSanPham}) vì đang có dữ liệu con liên kết: {string.Join("; ", lyDo)}. Vui lòng xóa các bản ghi liên quan trước.");

        existing.DangHoatDong = false;
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Đã xóa mềm sản phẩm {MaSanPham}.", existing.MaSanPham);
        auditLog.Record("Admin", "Mặt hàng", "Xóa mềm mặt hàng", existing.MaSanPham);
        return KetQuaThaoTac.Ok($"Đã xóa sản phẩm '{existing.TenSanPham}'.");
    }

    public async Task<IReadOnlyList<FeedCustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default)
    {
        return await db.KhachHangPhanPhoi.AsNoTracking()
            .OrderBy(c => c.MaKhachHang)
            .Select(c => ToCustomerDto(c))
            .ToListAsync(cancellationToken);
    }

    public async Task<FeedCustomerDto> CreateCustomerAsync(FeedCustomerDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerCode))
        {
            var count = await db.KhachHangPhanPhoi.CountAsync(cancellationToken);
            var prefix = dto.Group == "Trại nuôi" ? "TR" : dto.Group == "Hộ lẻ" ? "HL" : "DL";
            dto.CustomerCode = $"{prefix}-{count + 1:D3}";
        }

        var entity = new KhachHangPhanPhoiEntity
        {
            MaKhachHang = dto.CustomerCode.Trim().ToUpperInvariant(),
            TenKhachHang = dto.Name,
            MaSoThue = dto.TaxCode,
            SoHopDong = dto.ContractNo,
            DiaChi = dto.Address,
            NhomKhachHang = dto.Group,
            SoZalo = dto.ZaloPhone,
            TuyenBanHang = dto.Route,
            NhanVienPhuTrach = dto.SalesRep,
            NhomGia = dto.PriceTier,
            HanMucCongNo = dto.CreditLimit,
            CongNoHienTai = dto.CurrentDebt,
            SoNgayNo = dto.CreditDays,
            SoNgayQuaHan = dto.OverdueDays,
            DanhSachMaAo = [.. dto.PondCodes]
        };

        db.KhachHangPhanPhoi.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Kế toán", "Khách hàng", "Thêm khách hàng", $"{entity.MaKhachHang} - {entity.TenKhachHang}");
        return ToCustomerDto(entity);
    }

    public async Task<FeedCustomerDto?> UpdateCustomerAsync(string customerCode, FeedCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.KhachHangPhanPhoi.FirstOrDefaultAsync(c => c.MaKhachHang == customerCode, cancellationToken);
        if (existing is null) return null;

        existing.TenKhachHang = dto.Name;
        existing.NhomKhachHang = dto.Group;
        existing.SoZalo = dto.ZaloPhone;
        existing.TuyenBanHang = dto.Route;
        existing.NhomGia = dto.PriceTier;
        existing.HanMucCongNo = dto.CreditLimit;
        existing.CongNoHienTai = dto.CurrentDebt;
        existing.SoNgayQuaHan = dto.OverdueDays;

        await db.SaveChangesAsync(cancellationToken);
        return ToCustomerDto(existing);
    }

    public async Task<KetQuaThaoTac> DeleteCustomerAsync(string customerCode, CancellationToken cancellationToken = default)
    {
        var existing = await db.KhachHangPhanPhoi.FirstOrDefaultAsync(c => c.MaKhachHang == customerCode, cancellationToken);
        if (existing is null)
            return KetQuaThaoTac.Loi($"Không tìm thấy khách hàng '{customerCode}'.");

        var lyDo = new List<string>();
        if (existing.CongNoHienTai > 0)
            lyDo.Add($"còn công nợ hiện tại {existing.CongNoHienTai:N0} VND");

        var soDonHang = await db.DonBanHang.AsNoTracking()
            .CountAsync(o => o.TrangThai != "Đã xóa" && o.MaKhachHang == existing.MaKhachHang, cancellationToken);
        if (soDonHang > 0)
            lyDo.Add($"{soDonHang} đơn bán hàng");

        var soPhieuCod = await db.PhieuThuHoCod.AsNoTracking()
            .CountAsync(c => c.TrangThai != "Đã xóa" && c.TenKhachHang == existing.TenKhachHang, cancellationToken);
        if (soPhieuCod > 0)
            lyDo.Add($"{soPhieuCod} phiếu thu hộ COD");

        var soHoaDon = await db.HoaDonMuaBan.AsNoTracking()
            .CountAsync(i => i.MaDoiTac == existing.MaKhachHang || i.TenDoiTac == existing.TenKhachHang, cancellationToken);
        if (soHoaDon > 0)
            lyDo.Add($"{soHoaDon} hóa đơn mua bán");

        if (lyDo.Count > 0)
            return KetQuaThaoTac.Loi($"Không thể xóa khách hàng '{existing.TenKhachHang}' ({existing.MaKhachHang}) vì: {string.Join("; ", lyDo)}. Vui lòng xử lý/xóa các chứng từ con trước.");

        db.KhachHangPhanPhoi.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Đã xóa khách hàng {MaKhachHang}.", existing.MaKhachHang);
        auditLog.Record("Kế toán", "Khách hàng", "Xóa khách hàng", $"{existing.MaKhachHang} - {existing.TenKhachHang}");
        return KetQuaThaoTac.Ok($"Đã xóa khách hàng '{existing.TenKhachHang}'.");
    }

    public async Task<IReadOnlyList<FeedWarehouseLotDto>> GetWarehouseLotsAsync(CancellationToken cancellationToken = default)
    {
        return await db.LoTonKho.AsNoTracking()
            .OrderBy(l => l.MaKho)
            .ThenBy(l => l.HanSuDung)
            .Select(l => ToLotDto(l))
            .ToListAsync(cancellationToken);
    }

    public async Task<FeedWarehouseLotDto> CreateLotAsync(FeedWarehouseLotDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.LotCode))
        {
            var count = await db.LoTonKho.CountAsync(cancellationToken);
            dto.LotCode = $"LO-{DateTime.Now:yyMMdd}-{count + 1:D2}";
        }

        var sku = await db.SanPhamThucAn.AsNoTracking().FirstOrDefaultAsync(s => s.MaSanPham == dto.Sku, cancellationToken);
        if (sku is not null)
        {
            dto.ProductName = sku.TenSanPham;
            dto.WeightKgPerUnit = sku.TrongLuongKg;
            dto.IsNonFeed = sku.LaPhiCam;
        }

        var entity = new LoTonKhoEntity
        {
            MaLo = dto.LotCode,
            MaKho = dto.WarehouseCode,
            MaSanPham = dto.Sku,
            TenSanPham = dto.ProductName,
            TrongLuongKg = dto.WeightKgPerUnit,
            LaPhiCam = dto.IsNonFeed,
            SoLuongBao = dto.QuantityBags,
            NgaySanXuat = DateOnly.FromDateTime(dto.ManufactureDate),
            HanSuDung = DateOnly.FromDateTime(dto.ExpiryDate)
        };

        db.LoTonKho.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ToLotDto(entity);
    }

    public async Task<FeedWarehouseLotDto?> UpdateLotAsync(string lotCode, FeedWarehouseLotDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.LoTonKho.FirstOrDefaultAsync(l => l.MaLo == lotCode, cancellationToken);
        if (existing is null) return null;

        existing.MaKho = dto.WarehouseCode;
        existing.SoLuongBao = dto.QuantityBags;
        existing.NgaySanXuat = DateOnly.FromDateTime(dto.ManufactureDate);
        existing.HanSuDung = DateOnly.FromDateTime(dto.ExpiryDate);
        await db.SaveChangesAsync(cancellationToken);
        return ToLotDto(existing);
    }

    public async Task<KetQuaThaoTac> DeleteLotAsync(string lotCode, CancellationToken cancellationToken = default)
    {
        var existing = await db.LoTonKho.FirstOrDefaultAsync(l => l.MaLo == lotCode, cancellationToken);
        if (existing is null)
            return KetQuaThaoTac.Loi($"Không tìm thấy lô tồn kho '{lotCode}'.");

        if (existing.SoLuongBao > 0)
            return KetQuaThaoTac.Loi($"Không thể xóa lô tồn kho '{existing.MaLo}' ({existing.TenSanPham}) vì vẫn còn tồn {existing.SoLuongBao} bao trong kho. Vui lòng xuất hết hoặc điều chỉnh số lượng về 0 trước.");

        db.LoTonKho.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);
        return KetQuaThaoTac.Ok($"Đã xóa lô tồn kho '{existing.MaLo}'.");
    }

    public async Task<int> DeleteLotsByPrefixAsync(string lotCodePrefix, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(lotCodePrefix)) return 0;
        return await db.LoTonKho
            .Where(l => EF.Functions.ILike(l.MaLo, $"{lotCodePrefix}%"))
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<bool> RepackDamagedBagsAsync(RepackDamagedRequest req, CancellationToken cancellationToken = default)
    {
        var source = await db.LoTonKho.FirstOrDefaultAsync(l => l.MaLo == req.SourceLotCode, cancellationToken);
        if (source is null || req.DamagedBagsOut <= 0 || source.SoLuongBao < req.DamagedBagsOut)
            return false;

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        source.SoLuongBao -= req.DamagedBagsOut;
        var lossKg = Math.Max(0m, (req.DamagedBagsOut - req.RecoveredBagsIn) * source.TrongLuongKg);

        var errLot = await db.LoTonKho.FirstOrDefaultAsync(
            l => l.MaKho == "KHO-LOI" && l.MaSanPham == source.MaSanPham, cancellationToken);

        if (errLot is not null)
        {
            errLot.SoLuongBao += req.RecoveredBagsIn;
        }
        else
        {
            db.LoTonKho.Add(new LoTonKhoEntity
            {
                MaLo = $"LOT-LOI-{DateTime.Now:HHmmss}",
                MaKho = "KHO-LOI",
                MaSanPham = source.MaSanPham,
                TenSanPham = $"{source.TenSanPham} (Dồn bao rách)",
                TrongLuongKg = source.TrongLuongKg,
                LaPhiCam = source.LaPhiCam,
                SoLuongBao = req.RecoveredBagsIn,
                NgaySanXuat = source.NgaySanXuat,
                HanSuDung = source.HanSuDung
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        auditLog.Record("Thủ kho", "Kho Lỗi & Hao hụt", "Dồn bao rách", $"Xuất {req.DamagedBagsOut} bao {source.MaSanPham} → dồn {req.RecoveredBagsIn} bao KHO-LOI (hao hụt {lossKg:N0} kg)");
        return true;
    }

    public async Task<IReadOnlyList<FeedSalesOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await db.DonBanHang.AsNoTracking()
            .Where(o => o.TrangThai != "Đã xóa")
            .OrderByDescending(o => o.NgayDatHang)
            .ThenByDescending(o => o.MaDonHang)
            .ToListAsync(cancellationToken);

        var orderCodes = orders.Select(o => o.MaDonHang).ToList();
        var linesByOrder = (await db.ChiTietDonBanHang.AsNoTracking()
                .Where(ln => orderCodes.Contains(ln.MaDonHang))
                .ToListAsync(cancellationToken))
            .GroupBy(ln => ln.MaDonHang, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        return orders.Select(o => ToOrderDto(o, linesByOrder.GetValueOrDefault(o.MaDonHang, []))).ToList();
    }

    public async Task<FeedSalesOrderDto> CreateOrderAsync(FeedSalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

        // Kiểm tra ràng buộc khóa ngoại ở tầng code: khách hàng & mặt hàng phải tồn tại
        var cust = await db.KhachHangPhanPhoi.FirstOrDefaultAsync(c => c.MaKhachHang == dto.CustomerCode, cancellationToken)
            ?? throw new KeyNotFoundException($"Không tìm thấy khách hàng mã '{dto.CustomerCode}'.");

        var count = await db.DonBanHang.CountAsync(cancellationToken);
        var prefix = dto.OrderType == "Giao thẳng 3 bên" ? "GT" : dto.OrderType.StartsWith("Đổi") ? "TH" : "DH";
        dto.OrderCode = $"{prefix}-2026-{count + 101:D3}";
        dto.WarehouseCode = dto.OrderType == "Giao thẳng 3 bên" ? "KHO-THANG" : "KHO-CHINH";
        dto.CustomerName = cust.TenKhachHang;

        var projectedDebt = cust.CongNoHienTai + dto.GrandTotal;
        dto.OverCreditLimit = projectedDebt > cust.HanMucCongNo;
        dto.Status = dto.OverCreditLimit ? "Chờ duyệt vượt hạn mức" : "Đã duyệt";
        if (!dto.OverCreditLimit)
        {
            cust.CongNoHienTai = projectedDebt;
        }

        if (dto.WarehouseCode == "KHO-CHINH" && !dto.OverCreditLimit)
        {
            foreach (var line in dto.Lines)
            {
                var remaining = line.QuantityBags;
                var matchingLots = await db.LoTonKho
                    .Where(l => l.MaKho == "KHO-CHINH" && l.MaSanPham == line.Sku && l.SoLuongBao > 0)
                    .OrderBy(l => l.HanSuDung)
                    .ToListAsync(cancellationToken);

                foreach (var lot in matchingLots)
                {
                    if (remaining <= 0) break;
                    var deduct = Math.Min(lot.SoLuongBao, remaining);
                    lot.SoLuongBao -= deduct;
                    remaining -= deduct;
                }
            }
        }

        var entity = new DonBanHangEntity
        {
            MaDonHang = dto.OrderCode,
            LoaiDonHang = dto.OrderType,
            NgayDatHang = DateOnly.FromDateTime(dto.OrderDate),
            MaKhachHang = dto.CustomerCode,
            TenKhachHang = dto.CustomerName,
            MaAoNuoi = dto.PondCode,
            TenNhaMay = dto.SupplierName,
            MaKho = dto.WarehouseCode,
            BienSoXe = dto.VehiclePlate,
            PhiVanChuyen = dto.FreightFee,
            CoHoaDonNhaMay = dto.HasFactoryInvoice,
            VuotHanMucCongNo = dto.OverCreditLimit,
            TrangThai = dto.Status,
            GhiChu = dto.Note
        };

        var lineEntities = dto.Lines.Select(ln => new ChiTietDonBanHangEntity
        {
            MaDonHang = dto.OrderCode,
            MaSanPham = ln.Sku,
            TenSanPham = ln.ProductName,
            SoLuongBao = ln.QuantityBags,
            TrongLuongKg = ln.WeightKgPerUnit,
            LaPhiCam = ln.IsNonFeed,
            DonGia = ln.UnitPrice,
            ChietKhauTrucTiepMoiBao = ln.DirectDiscountPerBag,
            LaHangTang = ln.IsGift
        }).ToList();

        db.DonBanHang.Add(entity);
        db.ChiTietDonBanHang.AddRange(lineEntities);
        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        auditLog.Record("Kế toán bán hàng", dto.OrderType, "Lập chứng từ", $"{dto.OrderCode} - {dto.CustomerName}: {dto.TotalBags} bao - {dto.GrandTotal:N0} đ");
        return ToOrderDto(entity, lineEntities);
    }

    public async Task<FeedSalesOrderDto?> UpdateOrderAsync(string orderCode, FeedSalesOrderDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.DonBanHang.FirstOrDefaultAsync(o => o.MaDonHang == orderCode, cancellationToken);
        if (existing is null) return null;

        existing.BienSoXe = dto.VehiclePlate;
        existing.MaAoNuoi = dto.PondCode;
        existing.PhiVanChuyen = dto.FreightFee;
        existing.TrangThai = dto.Status;
        existing.GhiChu = dto.Note;
        await db.SaveChangesAsync(cancellationToken);

        var lines = await db.ChiTietDonBanHang.AsNoTracking().Where(l => l.MaDonHang == orderCode).ToListAsync(cancellationToken);
        return ToOrderDto(existing, lines);
    }

    public async Task<KetQuaThaoTac> DeleteOrderAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        var existing = await db.DonBanHang.FirstOrDefaultAsync(o => o.MaDonHang == orderCode && o.TrangThai != "Đã xóa", cancellationToken);
        if (existing is null)
            return KetQuaThaoTac.Loi($"Không tìm thấy đơn bán hàng '{orderCode}'.");

        var lyDo = new List<string>();

        var khoaKy = await db.KhoaKyKeToan.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        if (khoaKy is { DaKhoaSo: true } && string.CompareOrdinal(existing.NgayDatHang.ToString("yyyy-MM"), khoaKy.KhoaDenKy) <= 0)
            lyDo.Add($"kỳ kế toán đã khóa sổ đến tháng {khoaKy.KhoaDenKy}");

        var trangThaiCamXoa = new[] { "Đã duyệt", "Đang giao", "Hoàn tất", "Đã xuất kho", "Đã giao" };
        if (trangThaiCamXoa.Contains(existing.TrangThai, StringComparer.OrdinalIgnoreCase))
            lyDo.Add($"đơn hàng đang ở trạng thái '{existing.TrangThai}'");

        var soPhieuCod = await db.PhieuThuHoCod.AsNoTracking()
            .CountAsync(c => c.TrangThai != "Đã xóa" && c.MaDonHang == existing.MaDonHang, cancellationToken);
        if (soPhieuCod > 0)
            lyDo.Add($"đang có {soPhieuCod} phiếu thu hộ COD liên kết");

        var soHoaDon = await db.HoaDonMuaBan.AsNoTracking()
            .CountAsync(i => i.MaChungTuGoc == existing.MaDonHang, cancellationToken);
        if (soHoaDon > 0)
            lyDo.Add($"đã xuất {soHoaDon} hóa đơn mua bán");

        var activeTrips = await db.ChuyenXeGiaoHang.AsNoTracking()
            .Where(t => t.TrangThai != "Đã xóa" && !string.IsNullOrEmpty(t.DanhSachMaDonHang))
            .Select(t => new { t.MaChuyenXe, t.DanhSachMaDonHang })
            .ToListAsync(cancellationToken);
        var linkedTrips = activeTrips
            .Where(t => t.DanhSachMaDonHang
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Contains(existing.MaDonHang, StringComparer.OrdinalIgnoreCase))
            .Select(t => t.MaChuyenXe)
            .ToList();
        if (linkedTrips.Count > 0)
            lyDo.Add($"đang gắn trên chuyến xe {string.Join(", ", linkedTrips)}");

        if (lyDo.Count > 0)
            return KetQuaThaoTac.Loi($"Không thể xóa đơn bán hàng '{existing.MaDonHang}' vì: {string.Join("; ", lyDo)}. Vui lòng xử lý/gỡ các chứng từ liên quan trước.");

        existing.TrangThai = "Đã xóa";
        await db.SaveChangesAsync(cancellationToken);

        auditLog.Record("Kế toán bán hàng", existing.LoaiDonHang, "Xóa mềm đơn hàng", $"{existing.MaDonHang} - {existing.TenKhachHang}");
        return KetQuaThaoTac.Ok($"Đã xóa đơn bán hàng '{existing.MaDonHang}'.");
    }

    public async Task<FeedSalesOrderDto?> ApproveOrderAsync(string orderCode, bool approved, string note, CancellationToken cancellationToken = default)
    {
        var order = await db.DonBanHang.FirstOrDefaultAsync(o => o.MaDonHang == orderCode, cancellationToken);
        if (order is null) return null;

        var lines = await db.ChiTietDonBanHang.AsNoTracking().Where(l => l.MaDonHang == orderCode).ToListAsync(cancellationToken);

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        order.TrangThai = approved ? "Đã duyệt" : "Từ chối";
        if (!string.IsNullOrWhiteSpace(note)) order.GhiChu = $"{order.GhiChu} | GĐ: {note}";

        if (approved)
        {
            var cust = await db.KhachHangPhanPhoi.FirstOrDefaultAsync(c => c.MaKhachHang == order.MaKhachHang, cancellationToken);
            if (cust is not null) cust.CongNoHienTai += ToOrderDto(order, lines).GrandTotal;
        }

        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        auditLog.Record("Giám đốc", "Phê duyệt 1 chạm", approved ? "Duyệt vượt hạn mức" : "Từ chối đơn", $"{order.MaDonHang} - {order.TenKhachHang}");
        return ToOrderDto(order, lines);
    }

    public async Task<IReadOnlyList<CodCollectionDto>> GetCodCollectionsAsync(CancellationToken cancellationToken = default)
    {
        return await db.PhieuThuHoCod.AsNoTracking()
            .Where(c => c.TrangThai != "Đã xóa")
            .OrderByDescending(c => c.ThoiGianThu)
            .Select(c => ToCodDto(c))
            .ToListAsync(cancellationToken);
    }

    public async Task<CodCollectionDto> CreateCodAsync(CodCollectionDto dto, CancellationToken cancellationToken = default)
    {
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        var count = await db.PhieuThuHoCod.CountAsync(cancellationToken);
        var codCode = $"COD-2026-{count + 1:D2}";

        var entity = new PhieuThuHoCodEntity
        {
            MaPhieuCod = codCode,
            MaDonHang = dto.OrderCode ?? string.Empty,
            TenKhachHang = dto.CustomerName,
            NguoiThuTien = dto.CollectorName,
            SoTien = dto.Amount,
            ThoiGianThu = DateTimeOffset.UtcNow,
            TrangThai = "Tài xế đang giữ"
        };

        db.PhieuThuHoCod.Add(entity);
        var cust = await db.KhachHangPhanPhoi.FirstOrDefaultAsync(c => c.TenKhachHang == dto.CustomerName, cancellationToken);
        if (cust is not null) cust.CongNoHienTai = Math.Max(0m, cust.CongNoHienTai - dto.Amount);

        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        auditLog.Record(dto.CollectorName, "Thu hộ COD", "Bước 1: Báo đã thu tại trại", $"{entity.MaPhieuCod}: {entity.SoTien:N0} đ");
        return ToCodDto(entity);
    }

    public async Task<CodCollectionDto?> UpdateCodAsync(string codCode, CodCollectionDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.PhieuThuHoCod.FirstOrDefaultAsync(c => c.MaPhieuCod == codCode, cancellationToken);
        if (existing is null) return null;

        existing.MaDonHang = dto.OrderCode;
        existing.TenKhachHang = dto.CustomerName;
        existing.NguoiThuTien = dto.CollectorName;
        existing.SoTien = dto.Amount;
        existing.TrangThai = dto.Status;
        await db.SaveChangesAsync(cancellationToken);
        return ToCodDto(existing);
    }

    public async Task<KetQuaThaoTac> DeleteCodAsync(string codCode, CancellationToken cancellationToken = default)
    {
        var existing = await db.PhieuThuHoCod.FirstOrDefaultAsync(c => c.MaPhieuCod == codCode && c.TrangThai != "Đã xóa", cancellationToken);
        if (existing is null)
            return KetQuaThaoTac.Loi($"Không tìm thấy phiếu thu hộ COD '{codCode}'.");

        if (existing.TrangThai.Contains("xác nhận", StringComparison.OrdinalIgnoreCase) ||
            existing.TrangThai.Contains("Đã nộp", StringComparison.OrdinalIgnoreCase) ||
            existing.TrangThai.Contains("Hoàn tất", StringComparison.OrdinalIgnoreCase))
        {
            return KetQuaThaoTac.Loi($"Không thể xóa phiếu thu hộ COD '{existing.MaPhieuCod}' vì đang ở trạng thái '{existing.TrangThai}'.");
        }

        existing.TrangThai = "Đã xóa";
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Thủ quỹ", "Thu hộ COD", "Xóa mềm phiếu COD", existing.MaPhieuCod);
        return KetQuaThaoTac.Ok($"Đã xóa phiếu thu hộ COD '{existing.MaPhieuCod}'.");
    }

    public async Task<CodCollectionDto?> ConfirmCodReceiptAsync(string codCode, CancellationToken cancellationToken = default)
    {
        var cod = await db.PhieuThuHoCod.FirstOrDefaultAsync(c => c.MaPhieuCod == codCode, cancellationToken);
        if (cod is null) return null;

        cod.TrangThai = "Thủ quỹ đã xác nhận";
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Thủ quỹ", "Thu hộ COD", "Bước 2: Xác nhận nộp quỹ", $"{cod.MaPhieuCod}: {cod.SoTien:N0} đ");
        return ToCodDto(cod);
    }

    public async Task<IReadOnlyList<DispatchTripDto>> GetDispatchTripsAsync(CancellationToken cancellationToken = default)
    {
        return await db.ChuyenXeGiaoHang.AsNoTracking()
            .Where(t => t.TrangThai != "Đã xóa")
            .OrderByDescending(t => t.NgayGiaoHang)
            .Select(t => ToTripDto(t))
            .ToListAsync(cancellationToken);
    }

    public async Task<DispatchTripDto> CreateDispatchTripAsync(DispatchTripDto dto, CancellationToken cancellationToken = default)
    {
        var count = await db.ChuyenXeGiaoHang.CountAsync(cancellationToken);
        var prefix = dto.VehicleType.Contains("Ghe", StringComparison.OrdinalIgnoreCase) ? "GHE" : "XE";
        var entity = new ChuyenXeGiaoHangEntity
        {
            MaChuyenXe = $"{prefix}-2026-{count + 1:D2}",
            NgayGiaoHang = DateOnly.FromDateTime(dto.TripDate),
            LoaiPhuongTien = dto.VehicleType,
            BienSoXe = dto.VehiclePlate,
            TenTaiXe = dto.DriverName,
            TuyenDuong = dto.Route,
            TaiTrongToiDaTan = dto.CapacityTons,
            TaiTrongDaXepTan = dto.LoadedTons,
            DanhSachMaDonHang = dto.OrderCodes,
            ChiPhiVanTai = dto.FreightCost,
            DonGiaBocXepMoiTan = dto.StevedoreRatePerTon,
            DaXacNhanEpod = dto.HasEpod,
            TrangThai = dto.Status
        };

        db.ChuyenXeGiaoHang.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Điều vận", "Ghép tải trọng xe", "Lập lệnh điều xe", $"{entity.MaChuyenXe} ({entity.BienSoXe})");
        return ToTripDto(entity);
    }

    public async Task<DispatchTripDto?> UpdateDispatchTripAsync(string tripCode, DispatchTripDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.ChuyenXeGiaoHang.FirstOrDefaultAsync(t => t.MaChuyenXe == tripCode, cancellationToken);
        if (existing is null) return null;

        existing.LoaiPhuongTien = dto.VehicleType;
        existing.BienSoXe = dto.VehiclePlate;
        existing.TenTaiXe = dto.DriverName;
        existing.TuyenDuong = dto.Route;
        existing.TaiTrongToiDaTan = dto.CapacityTons;
        existing.TaiTrongDaXepTan = dto.LoadedTons;
        existing.DanhSachMaDonHang = dto.OrderCodes;
        existing.ChiPhiVanTai = dto.FreightCost;
        await db.SaveChangesAsync(cancellationToken);
        return ToTripDto(existing);
    }

    public async Task<KetQuaThaoTac> DeleteDispatchTripAsync(string tripCode, CancellationToken cancellationToken = default)
    {
        var existing = await db.ChuyenXeGiaoHang.FirstOrDefaultAsync(t => t.MaChuyenXe == tripCode && t.TrangThai != "Đã xóa", cancellationToken);
        if (existing is null)
            return KetQuaThaoTac.Loi($"Không tìm thấy chuyến xe '{tripCode}'.");

        var lyDo = new List<string>();
        if (existing.DaXacNhanEpod)
            lyDo.Add("chuyến xe đã xác nhận giao hàng e-POD");

        var trangThaiCamXoa = new[] { "Đang giao", "Hoàn tất", "Đã giao" };
        if (trangThaiCamXoa.Contains(existing.TrangThai, StringComparer.OrdinalIgnoreCase))
            lyDo.Add($"chuyến xe đang ở trạng thái '{existing.TrangThai}'");

        if (!string.IsNullOrWhiteSpace(existing.DanhSachMaDonHang))
            lyDo.Add($"đang gắn các đơn hàng ({existing.DanhSachMaDonHang})");

        if (lyDo.Count > 0)
            return KetQuaThaoTac.Loi($"Không thể xóa chuyến xe '{existing.MaChuyenXe}' vì: {string.Join("; ", lyDo)}. Vui lòng gỡ đơn hàng hoặc kiểm tra lại trạng thái chuyến xe trước.");

        existing.TrangThai = "Đã xóa";
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Điều vận", "Chuyến xe giao hàng", "Xóa mềm chuyến xe", existing.MaChuyenXe);
        return KetQuaThaoTac.Ok($"Đã xóa chuyến xe '{existing.MaChuyenXe}'.");
    }

    public async Task<DispatchTripDto?> ConfirmEpodAsync(string tripCode, CancellationToken cancellationToken = default)
    {
        var trip = await db.ChuyenXeGiaoHang.FirstOrDefaultAsync(t => t.MaChuyenXe == tripCode, cancellationToken);
        if (trip is null) return null;

        trip.DaXacNhanEpod = true;
        trip.TrangThai = "Hoàn tất";
        await db.SaveChangesAsync(cancellationToken);
        auditLog.Record("Tài xế", "e-POD", "Xác nhận giao hàng điện tử", $"{trip.MaChuyenXe} - {trip.TuyenDuong}");
        return ToTripDto(trip);
    }

    public void ResetData()
    {
        // Không tự động xóa dữ liệu trên PostgreSQL thật khi bấm Reset Demo
    }

    private async Task CascadeDeleteOrdersCoreAsync(List<string> orderCodes, CancellationToken cancellationToken)
    {
        await db.ChiTietDonBanHang.Where(ln => orderCodes.Contains(ln.MaDonHang)).ExecuteDeleteAsync(cancellationToken);
        await db.PhieuThuHoCod.Where(c => orderCodes.Contains(c.MaDonHang)).ExecuteDeleteAsync(cancellationToken);
        await db.HoaDonMuaBan.Where(i => orderCodes.Contains(i.MaChungTuGoc)).ExecuteDeleteAsync(cancellationToken);
        await db.DonBanHang.Where(o => orderCodes.Contains(o.MaDonHang)).ExecuteDeleteAsync(cancellationToken);

        var trips = await db.ChuyenXeGiaoHang.ToListAsync(cancellationToken);
        foreach (var trip in trips)
        {
            if (string.IsNullOrWhiteSpace(trip.DanhSachMaDonHang)) continue;
            var remaining = trip.DanhSachMaDonHang
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(code => !orderCodes.Contains(code, StringComparer.OrdinalIgnoreCase))
                .ToList();
            trip.DanhSachMaDonHang = string.Join(", ", remaining);
        }
    }

    private static FeedSkuDto ToSkuDto(SanPhamThucAnEntity s) => new()
    {
        Sku = s.MaSanPham,
        Name = s.TenSanPham,
        CategoryCode = s.MaLoai,
        Brand = s.ThuongHieu,
        Species = s.DoiTuongNuoi,
        Unit = s.DonViTinh,
        BaseUnitCode = s.MaDvtCoSo,
        WeightKgPerUnit = s.TrongLuongKg,
        ContractNo = s.SoHopDong,
        DetailInfo = s.ThongTinChiTiet,
        IsNonFeed = s.LaPhiCam,
        PelletSize = s.CoVien,
        ProteinPercent = s.DoDamPhanTram,
        CostPrice = s.GiaVon,
        SalePrice = s.GiaBan,
        MinStockBags = s.TonToiThieuBao,
        IsActive = s.DangHoatDong
    };

    private static FeedCustomerDto ToCustomerDto(KhachHangPhanPhoiEntity c) => new()
    {
        CustomerCode = c.MaKhachHang,
        Name = c.TenKhachHang,
        TaxCode = c.MaSoThue,
        ContractNo = c.SoHopDong,
        Address = c.DiaChi,
        Group = c.NhomKhachHang,
        ZaloPhone = c.SoZalo,
        Route = c.TuyenBanHang,
        SalesRep = c.NhanVienPhuTrach,
        PriceTier = c.NhomGia,
        CreditLimit = c.HanMucCongNo,
        CurrentDebt = c.CongNoHienTai,
        CreditDays = c.SoNgayNo,
        OverdueDays = c.SoNgayQuaHan,
        PondCodes = [.. c.DanhSachMaAo]
    };

    private static FeedWarehouseLotDto ToLotDto(LoTonKhoEntity l) => new()
    {
        LotCode = l.MaLo,
        WarehouseCode = l.MaKho,
        Sku = l.MaSanPham,
        ProductName = l.TenSanPham,
        WeightKgPerUnit = l.TrongLuongKg,
        IsNonFeed = l.LaPhiCam,
        QuantityBags = l.SoLuongBao,
        ManufactureDate = l.NgaySanXuat.ToDateTime(TimeOnly.MinValue),
        ExpiryDate = l.HanSuDung.ToDateTime(TimeOnly.MinValue)
    };

    private static FeedSalesOrderDto ToOrderDto(DonBanHangEntity o, List<ChiTietDonBanHangEntity> lines) => new()
    {
        OrderCode = o.MaDonHang,
        OrderType = o.LoaiDonHang,
        OrderDate = o.NgayDatHang.ToDateTime(TimeOnly.MinValue),
        CustomerCode = o.MaKhachHang,
        CustomerName = o.TenKhachHang,
        PondCode = o.MaAoNuoi,
        SupplierName = o.TenNhaMay,
        WarehouseCode = o.MaKho,
        VehiclePlate = o.BienSoXe,
        FreightFee = o.PhiVanChuyen,
        HasFactoryInvoice = o.CoHoaDonNhaMay,
        OverCreditLimit = o.VuotHanMucCongNo,
        Status = o.TrangThai,
        Note = o.GhiChu,
        Lines = lines.Select(ln => new FeedOrderLineDto
        {
            Sku = ln.MaSanPham,
            ProductName = ln.TenSanPham,
            QuantityBags = ln.SoLuongBao,
            WeightKgPerUnit = ln.TrongLuongKg,
            IsNonFeed = ln.LaPhiCam,
            UnitPrice = ln.DonGia,
            DirectDiscountPerBag = ln.ChietKhauTrucTiepMoiBao,
            IsGift = ln.LaHangTang
        }).ToList()
    };

    private static CodCollectionDto ToCodDto(PhieuThuHoCodEntity c) => new()
    {
        CodCode = c.MaPhieuCod,
        OrderCode = c.MaDonHang,
        CustomerName = c.TenKhachHang,
        CollectorName = c.NguoiThuTien,
        Amount = c.SoTien,
        CollectedAt = c.ThoiGianThu.LocalDateTime,
        Status = c.TrangThai
    };

    private static DispatchTripDto ToTripDto(ChuyenXeGiaoHangEntity t) => new()
    {
        TripCode = t.MaChuyenXe,
        TripDate = t.NgayGiaoHang.ToDateTime(TimeOnly.MinValue),
        VehicleType = t.LoaiPhuongTien,
        VehiclePlate = t.BienSoXe,
        DriverName = t.TenTaiXe,
        Route = t.TuyenDuong,
        CapacityTons = t.TaiTrongToiDaTan,
        LoadedTons = t.TaiTrongDaXepTan,
        OrderCodes = t.DanhSachMaDonHang,
        FreightCost = t.ChiPhiVanTai,
        StevedoreRatePerTon = t.DonGiaBocXepMoiTan,
        HasEpod = t.DaXacNhanEpod,
        Status = t.TrangThai
    };
}
