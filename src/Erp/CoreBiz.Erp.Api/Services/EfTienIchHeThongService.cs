using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Services;

public class EfTienIchHeThongService(
    ErpDbContext db,
    IAuditLogService nhatKyService) : ITienIchHeThongService
{
    public async Task<KetQuaNhatKyPhanTrangDto> LayNhatKyPhanTrangAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        string? phanHe,
        string? tuKhoa,
        int trang = 1,
        int kichThuocTrang = 20,
        CancellationToken cancellationToken = default)
    {
        trang = Math.Max(1, trang);
        kichThuocTrang = Math.Clamp(kichThuocTrang, 10, 100);

        var truyVan = db.NhatKyHeThong.AsNoTracking().AsQueryable();

        if (tuNgay.HasValue)
        {
            var batDauUtc = new DateTimeOffset(tuNgay.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(7)).ToUniversalTime();
            truyVan = truyVan.Where(x => x.ThoiGian >= batDauUtc);
        }

        if (denNgay.HasValue)
        {
            var ketThucUtc = new DateTimeOffset(denNgay.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(7)).ToUniversalTime();
            truyVan = truyVan.Where(x => x.ThoiGian < ketThucUtc);
        }

        if (!string.IsNullOrWhiteSpace(phanHe))
        {
            var phanHeLoc = phanHe.Trim();
            truyVan = truyVan.Where(x => x.PhanHe == phanHeLoc);
        }

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var pattern = $"%{tuKhoa.Trim()}%";
            truyVan = truyVan.Where(x =>
                EF.Functions.ILike(x.NguoiThucHien, pattern) ||
                EF.Functions.ILike(x.PhanHe, pattern) ||
                EF.Functions.ILike(x.HanhDong, pattern) ||
                EF.Functions.ILike(x.ChiTiet, pattern));
        }

        var tongSoDong = await truyVan.CountAsync(cancellationToken);

        var danhSach = await truyVan
            .OrderByDescending(x => x.ThoiGian)
            .Skip((trang - 1) * kichThuocTrang)
            .Take(kichThuocTrang)
            .Select(x => new AuditLogDto
            {
                Timestamp = x.ThoiGian.LocalDateTime,
                Actor = x.NguoiThucHien,
                Module = x.PhanHe,
                Action = x.HanhDong,
                Detail = x.ChiTiet
            })
            .ToListAsync(cancellationToken);

        var danhSachPhanHe = await db.NhatKyHeThong.AsNoTracking()
            .Where(x => !string.IsNullOrEmpty(x.PhanHe))
            .Select(x => x.PhanHe)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);

        return new KetQuaNhatKyPhanTrangDto
        {
            DanhSach = danhSach,
            TongSoDong = tongSoDong,
            TrangHienTai = trang,
            KichThuocTrang = kichThuocTrang,
            DanhSachPhanHe = danhSachPhanHe
        };
    }

    public async Task<IReadOnlyList<CanhBaoHeThongDto>> LayDanhSachCanhBaoAsync(CancellationToken cancellationToken = default)
    {
        var ketQua = new List<CanhBaoHeThongDto>();
        var homNay = DateOnly.FromDateTime(DateTime.Today);

        // 1. Cảnh báo lô hàng sắp hết hạn (<= 30 ngày) hoặc đã hết hạn
        var dsLo = await db.LoTonKho.AsNoTracking()
            .Where(l => l.SoLuongBao > 0)
            .ToListAsync(cancellationToken);

        foreach (var lo in dsLo.OrderBy(l => l.HanSuDung))
        {
            var soNgayConLai = lo.HanSuDung.DayNumber - homNay.DayNumber;
            if (soNgayConLai <= 30)
            {
                var hetHan = soNgayConLai < 0;
                ketQua.Add(new CanhBaoHeThongDto
                {
                    LoaiCanhBao = "Hạn sử dụng",
                    MucDo = hetHan || soNgayConLai <= 7 ? "danger" : "warning",
                    MaLienQuan = lo.MaLo,
                    TieuDe = hetHan
                        ? $"Lô {lo.MaLo} đã quá hạn {-soNgayConLai} ngày"
                        : $"Lô {lo.MaLo} sắp hết hạn (còn {soNgayConLai} ngày)",
                    ChiTiet = $"{lo.TenSanPham} • Kho {lo.MaKho} • Tồn {lo.SoLuongBao} bao • HSD {lo.HanSuDung:dd/MM/yyyy}",
                    DuongDan = $"/FeedInventory?code={Uri.EscapeDataString(lo.MaLo)}"
                });
            }
        }

        // 2. Cảnh báo sản phẩm tồn kho dưới mức tối thiểu
        var tonTheoSp = dsLo
            .GroupBy(l => l.MaSanPham, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.SoLuongBao), StringComparer.OrdinalIgnoreCase);

        var dsSp = await db.SanPhamThucAn.AsNoTracking()
            .Where(s => s.DangHoatDong && s.TonToiThieuBao > 0)
            .ToListAsync(cancellationToken);

        foreach (var sp in dsSp)
        {
            var tonHienTai = tonTheoSp.GetValueOrDefault(sp.MaSanPham, 0);
            if (tonHienTai < sp.TonToiThieuBao)
            {
                ketQua.Add(new CanhBaoHeThongDto
                {
                    LoaiCanhBao = "Tồn kho thấp",
                    MucDo = tonHienTai == 0 ? "danger" : "warning",
                    MaLienQuan = sp.MaSanPham,
                    TieuDe = $"{sp.MaSanPham} dưới tồn tối thiểu ({tonHienTai}/{sp.TonToiThieuBao} bao)",
                    ChiTiet = $"{sp.TenSanPham} • Cần nhập bổ sung thêm ít nhất {sp.TonToiThieuBao - tonHienTai} bao",
                    DuongDan = $"/FeedMaster?code={Uri.EscapeDataString(sp.MaSanPham)}"
                });
            }
        }

        // 3. Cảnh báo đơn hàng chờ Giám đốc duyệt vượt hạn mức
        var donChoDuyet = await db.DonBanHang.AsNoTracking()
            .Where(o => o.TrangThai == "Chờ duyệt vượt hạn mức")
            .OrderByDescending(o => o.NgayDatHang)
            .ToListAsync(cancellationToken);

        foreach (var don in donChoDuyet)
        {
            ketQua.Add(new CanhBaoHeThongDto
            {
                LoaiCanhBao = "Chờ duyệt đơn",
                MucDo = "danger",
                MaLienQuan = don.MaDonHang,
                TieuDe = $"Đơn {don.MaDonHang} chờ duyệt vượt hạn mức",
                ChiTiet = $"Khách hàng: {don.TenKhachHang} • Ngày đặt: {don.NgayDatHang:dd/MM/yyyy}",
                DuongDan = $"/FeedOrders?code={Uri.EscapeDataString(don.MaDonHang)}"
            });
        }

        // 4. Cảnh báo khách hàng vượt hạn mức công nợ hoặc quá hạn > 15 ngày
        var dsKhach = await db.KhachHangPhanPhoi.AsNoTracking()
            .Where(k => k.SoNgayQuaHan > 15 || (k.HanMucCongNo > 0 && k.CongNoHienTai > k.HanMucCongNo))
            .OrderByDescending(k => k.SoNgayQuaHan)
            .ToListAsync(cancellationToken);

        foreach (var kh in dsKhach)
        {
            var vuotHanMuc = kh.HanMucCongNo > 0 && kh.CongNoHienTai > kh.HanMucCongNo;
            ketQua.Add(new CanhBaoHeThongDto
            {
                LoaiCanhBao = "Công nợ",
                MucDo = "danger",
                MaLienQuan = kh.MaKhachHang,
                TieuDe = vuotHanMuc
                    ? $"{kh.TenKhachHang} vượt hạn mức công nợ"
                    : $"{kh.TenKhachHang} quá hạn nợ {kh.SoNgayQuaHan} ngày",
                ChiTiet = $"Nợ hiện tại: {kh.CongNoHienTai:N0} / Hạn mức: {kh.HanMucCongNo:N0} VND • Quá hạn: {kh.SoNgayQuaHan} ngày",
                DuongDan = $"/FeedDebtCod?code={Uri.EscapeDataString(kh.MaKhachHang)}"
            });
        }

        return ketQua;
    }

    public async Task<IReadOnlyList<BanGhiDaXoaDto>> LayDanhSachThungRacAsync(CancellationToken cancellationToken = default)
    {
        var ketQua = new List<BanGhiDaXoaDto>();

        var dvtDaXoa = await db.DonViTinh.AsNoTracking().Where(x => !x.DangHoatDong && !x.LaBanLichSu).ToListAsync(cancellationToken);
        ketQua.AddRange(dvtDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "DonViTinh",
            TenPhanHe = "Đơn vị tính",
            MaBanGhi = x.MaDvt,
            TenHienThi = x.TenDvt,
            GhiChu = $"1 {x.MaDvt} = {x.HeSoQuyDoi:0.###} {x.MaDvtCoSo}"
        }));

        var loaiDaXoa = await db.LoaiSanPham.AsNoTracking().Where(x => !x.DangHoatDong).ToListAsync(cancellationToken);
        ketQua.AddRange(loaiDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "LoaiSanPham",
            TenPhanHe = "Loại sản phẩm",
            MaBanGhi = x.MaLoai,
            TenHienThi = x.TenLoai,
            GhiChu = x.MoTa
        }));

        var nccDaXoa = await db.NhaCungCap.AsNoTracking().Where(x => !x.DangHoatDong).ToListAsync(cancellationToken);
        ketQua.AddRange(nccDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "NhaCungCap",
            TenPhanHe = "Nhà cung cấp",
            MaBanGhi = x.MaNcc,
            TenHienThi = x.TenCongTy,
            GhiChu = $"MST: {x.MaSoThue} • HĐ: {x.SoHopDong}"
        }));

        var vtDaXoa = await db.CongTyVanTai.AsNoTracking().Where(x => !x.DangHoatDong).ToListAsync(cancellationToken);
        ketQua.AddRange(vtDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "CongTyVanTai",
            TenPhanHe = "Công ty vận tải",
            MaBanGhi = x.MaVanTai,
            TenHienThi = x.TenCongTy,
            GhiChu = $"Biển số: {x.BienSoXe} • Tuyến: {x.TuyenChinh}"
        }));

        var spDaXoa = await db.SanPhamThucAn.AsNoTracking().Where(x => !x.DangHoatDong && !x.LaBanLichSu).ToListAsync(cancellationToken);
        ketQua.AddRange(spDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "SanPhamThucAn",
            TenPhanHe = "Sản phẩm & Giá bán",
            MaBanGhi = x.MaSanPham,
            TenHienThi = x.TenSanPham,
            GhiChu = $"{x.ThuongHieu} • Giá bán: {x.GiaBan:N0} VND"
        }));

        var pnkDaXoa = await db.PhieuNhapKho.AsNoTracking().Where(x => x.TrangThaiKho == "Đã xóa").ToListAsync(cancellationToken);
        ketQua.AddRange(pnkDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "PhieuNhapKho",
            TenPhanHe = "Phiếu nhập kho",
            MaBanGhi = x.MaPhieuNhap,
            TenHienThi = x.TenNcc,
            GhiChu = $"Ngày nhập: {x.NgayNhap:dd/MM/yyyy} • Kho {x.MaKho}"
        }));

        var donDaXoa = await db.DonBanHang.AsNoTracking().Where(x => x.TrangThai == "Đã xóa").ToListAsync(cancellationToken);
        ketQua.AddRange(donDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "DonBanHang",
            TenPhanHe = "Đơn bán hàng",
            MaBanGhi = x.MaDonHang,
            TenHienThi = x.TenKhachHang,
            GhiChu = $"Ngày đặt: {x.NgayDatHang:dd/MM/yyyy} • {x.LoaiDonHang}"
        }));

        var codDaXoa = await db.PhieuThuHoCod.AsNoTracking().Where(x => x.TrangThai == "Đã xóa").ToListAsync(cancellationToken);
        ketQua.AddRange(codDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "PhieuThuHoCod",
            TenPhanHe = "Phiếu thu hộ COD",
            MaBanGhi = x.MaPhieuCod,
            TenHienThi = x.TenKhachHang,
            GhiChu = $"Đơn: {x.MaDonHang} • Số tiền: {x.SoTien:N0} VND"
        }));

        var xeDaXoa = await db.ChuyenXeGiaoHang.AsNoTracking().Where(x => x.TrangThai == "Đã xóa").ToListAsync(cancellationToken);
        ketQua.AddRange(xeDaXoa.Select(x => new BanGhiDaXoaDto
        {
            LoaiBang = "ChuyenXeGiaoHang",
            TenPhanHe = "Chuyến xe giao hàng",
            MaBanGhi = x.MaChuyenXe,
            TenHienThi = x.TuyenDuong,
            GhiChu = $"Biển số: {x.BienSoXe} • Tài xế: {x.TenTaiXe}"
        }));

        return ketQua;
    }

    public async Task<KetQuaThaoTac> KhoiPhucBanGhiAsync(string loaiBang, string maBanGhi, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(loaiBang) || string.IsNullOrWhiteSpace(maBanGhi))
            return KetQuaThaoTac.Loi("Thiếu thông tin loại bảng hoặc mã bản ghi cần khôi phục.");

        switch (loaiBang.Trim())
        {
            case "DonViTinh":
            {
                var e = await db.DonViTinh.FirstOrDefaultAsync(x => x.MaDvt == maBanGhi && !x.DangHoatDong && !x.LaBanLichSu, cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy ĐVT đã xóa '{maBanGhi}'.");
                if (await db.DonViTinh.AnyAsync(x => x.MaDvt == maBanGhi && x.DangHoatDong, cancellationToken))
                    return KetQuaThaoTac.Loi($"Đã có ĐVT '{maBanGhi}' đang hoạt động, không thể khôi phục trùng mã.");
                e.DangHoatDong = true;
                break;
            }
            case "LoaiSanPham":
            {
                var e = await db.LoaiSanPham.FirstOrDefaultAsync(x => x.MaLoai == maBanGhi && !x.DangHoatDong, cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy loại sản phẩm đã xóa '{maBanGhi}'.");
                e.DangHoatDong = true;
                break;
            }
            case "NhaCungCap":
            {
                var e = await db.NhaCungCap.FirstOrDefaultAsync(x => x.MaNcc == maBanGhi && !x.DangHoatDong, cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy nhà cung cấp đã xóa '{maBanGhi}'.");
                e.DangHoatDong = true;
                break;
            }
            case "CongTyVanTai":
            {
                var e = await db.CongTyVanTai.FirstOrDefaultAsync(x => x.MaVanTai == maBanGhi && !x.DangHoatDong, cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy công ty vận tải đã xóa '{maBanGhi}'.");
                e.DangHoatDong = true;
                break;
            }
            case "SanPhamThucAn":
            {
                var e = await db.SanPhamThucAn.FirstOrDefaultAsync(x => x.MaSanPham == maBanGhi && !x.DangHoatDong && !x.LaBanLichSu, cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy sản phẩm đã xóa '{maBanGhi}'.");
                if (await db.SanPhamThucAn.AnyAsync(x => x.MaSanPham == maBanGhi && x.DangHoatDong, cancellationToken))
                    return KetQuaThaoTac.Loi($"Đã có sản phẩm '{maBanGhi}' đang hoạt động, không thể khôi phục trùng mã.");
                e.DangHoatDong = true;
                break;
            }
            case "PhieuNhapKho":
            {
                var e = await db.PhieuNhapKho.FirstOrDefaultAsync(x => x.MaPhieuNhap == maBanGhi && x.TrangThaiKho == "Đã xóa", cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy phiếu nhập kho đã xóa '{maBanGhi}'.");
                e.TrangThaiKho = "Đã nhập kho";
                break;
            }
            case "DonBanHang":
            {
                var e = await db.DonBanHang.FirstOrDefaultAsync(x => x.MaDonHang == maBanGhi && x.TrangThai == "Đã xóa", cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy đơn bán hàng đã xóa '{maBanGhi}'.");
                e.TrangThai = "Chờ duyệt";
                break;
            }
            case "PhieuThuHoCod":
            {
                var e = await db.PhieuThuHoCod.FirstOrDefaultAsync(x => x.MaPhieuCod == maBanGhi && x.TrangThai == "Đã xóa", cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy phiếu COD đã xóa '{maBanGhi}'.");
                e.TrangThai = "Tài xế đang giữ";
                break;
            }
            case "ChuyenXeGiaoHang":
            {
                var e = await db.ChuyenXeGiaoHang.FirstOrDefaultAsync(x => x.MaChuyenXe == maBanGhi && x.TrangThai == "Đã xóa", cancellationToken);
                if (e is null) return KetQuaThaoTac.Loi($"Không tìm thấy chuyến xe đã xóa '{maBanGhi}'.");
                e.TrangThai = "Chờ xuất bến";
                break;
            }
            default:
                return KetQuaThaoTac.Loi($"Loại bảng '{loaiBang}' chưa hỗ trợ khôi phục.");
        }

        await db.SaveChangesAsync(cancellationToken);
        nhatKyService.Record("Admin", "Thùng rác", "Khôi phục dữ liệu", $"{loaiBang}: {maBanGhi}");
        return KetQuaThaoTac.Ok($"Đã khôi phục thành công bản ghi '{maBanGhi}'.");
    }

    public async Task<IReadOnlyList<PhienBanLichSuDto>> LayLichSuPhienBanAsync(string loaiBang, string maBanGhi, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(loaiBang) || string.IsNullOrWhiteSpace(maBanGhi))
            return [];

        if (loaiBang.Equals("DonViTinh", StringComparison.OrdinalIgnoreCase))
        {
            var rows = await db.DonViTinh.AsNoTracking()
                .Where(x => x.MaDvt == maBanGhi)
                .OrderByDescending(x => x.DangHoatDong)
                .ThenByDescending(x => x.NgayHieuLuc)
                .ToListAsync(cancellationToken);

            return rows.Select(x => new PhienBanLichSuDto
            {
                KhoaBanGhi = x.Key,
                MaBanGhi = x.MaDvt,
                TenHienThi = x.TenDvt,
                NgayHieuLuc = x.NgayHieuLuc.LocalDateTime,
                DangHieuLuc = x.DangHoatDong,
                TrangThai = x.DangHoatDong ? "Đang hiệu lực" : x.LaBanLichSu ? "Phiên bản cũ" : "Đã xóa mềm",
                ThongSoChinh = $"1 {x.MaDvt} = {x.HeSoQuyDoi:0.###} {x.MaDvtCoSo}",
                GhiChu = x.DienGiai
            }).ToList();
        }

        if (loaiBang.Equals("SanPhamThucAn", StringComparison.OrdinalIgnoreCase))
        {
            var rows = await db.SanPhamThucAn.AsNoTracking()
                .Where(x => x.MaSanPham == maBanGhi)
                .OrderByDescending(x => x.DangHoatDong)
                .ThenByDescending(x => x.NgayHieuLuc)
                .ToListAsync(cancellationToken);

            return rows.Select(x => new PhienBanLichSuDto
            {
                KhoaBanGhi = x.Key,
                MaBanGhi = x.MaSanPham,
                TenHienThi = x.TenSanPham,
                NgayHieuLuc = x.NgayHieuLuc.LocalDateTime,
                DangHieuLuc = x.DangHoatDong,
                TrangThai = x.DangHoatDong ? "Đang hiệu lực" : x.LaBanLichSu ? "Phiên bản cũ" : "Đã xóa mềm",
                ThongSoChinh = $"Giá bán: {x.GiaBan:N0} VND | Giá vốn: {x.GiaVon:N0} VND | {x.TrongLuongKg:0.###}kg/{x.DonViTinh}",
                GhiChu = $"{x.ThuongHieu} • {x.DoiTuongNuoi} • {x.CoVien}"
            }).ToList();
        }

        return [];
    }
}

