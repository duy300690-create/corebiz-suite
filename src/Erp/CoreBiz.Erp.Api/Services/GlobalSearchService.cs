using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Services;

/// <summary>
/// Tra cứu mã nhanh tối ưu hiệu năng: đẩy toàn bộ điều kiện WHERE (ILIKE) và LIMIT (Take) xuống PostgreSQL,
/// chỉ đọc tối đa vài dòng mỗi màn hình, không bao giờ tải toàn bộ bảng lên RAM.
/// </summary>
public class GlobalSearchService(ErpDbContext db) : IGlobalSearchService
{
    public async Task<IReadOnlyList<GlobalCodeSearchResultDto>> SearchByCodeAsync(
        string? keyword,
        string? nhomManHinh = null,
        CancellationToken cancellationToken = default)
    {
        var q = (keyword ?? string.Empty).Trim();
        var coTuKhoa = !string.IsNullOrWhiteSpace(q);
        var pattern = $"%{q}%";
        var nhom = (nhomManHinh ?? string.Empty).Trim();
        var locTheoNhom = !string.IsNullOrWhiteSpace(nhom);

        // Nếu chọn riêng 1 màn hình thì trả nhiều hơn (20 dòng); nếu quét tất cả thì mỗi bảng tối đa 5 dòng (hoặc 4 khi chưa gõ)
        var gioiHan = locTheoNhom ? 20 : (coTuKhoa ? 6 : 4);
        var ketQua = new List<GlobalCodeSearchResultDto>();

        bool CanQuet(string maNhom) => !locTheoNhom || nhom.Equals(maNhom, StringComparison.OrdinalIgnoreCase);

        // 1. Đơn vị tính
        if (CanQuet("DVT"))
        {
            var query = db.DonViTinh.AsNoTracking().Where(x => x.DangHoatDong);
            if (coTuKhoa)
                query = query.Where(x => EF.Functions.ILike(x.MaDvt, pattern) || EF.Functions.ILike(x.TenDvt, pattern));

            var items = await query.OrderBy(x => x.MaDvt).Take(gioiHan)
                .Select(u => new GlobalCodeSearchResultDto
                {
                    Code = u.MaDvt,
                    ModuleName = "1. Đơn vị tính & Loại SP (ĐVT)",
                    Title = u.TenDvt,
                    Subtitle = $"1 {u.MaDvt} = {u.HeSoQuyDoi:0.###} {u.MaDvtCoSo}" + (string.IsNullOrEmpty(u.DienGiai) ? "" : $" • {u.DienGiai}"),
                    Route = $"/SmeUnitsCategories?code={Uri.EscapeDataString(u.MaDvt)}"
                }).ToListAsync(cancellationToken);
            ketQua.AddRange(items);
        }

        // 2. Loại sản phẩm
        if (CanQuet("LOAISP"))
        {
            var query = db.LoaiSanPham.AsNoTracking().Where(x => x.DangHoatDong);
            if (coTuKhoa)
                query = query.Where(x => EF.Functions.ILike(x.MaLoai, pattern) || EF.Functions.ILike(x.TenLoai, pattern));

            var items = await query.OrderBy(x => x.MaLoai).Take(gioiHan)
                .Select(c => new GlobalCodeSearchResultDto
                {
                    Code = c.MaLoai,
                    ModuleName = "1. Đơn vị tính & Loại SP (Loại SP)",
                    Title = c.TenLoai,
                    Subtitle = $"ĐVT mặc định: {c.DvtMacDinh}" + (string.IsNullOrEmpty(c.MoTa) ? "" : $" • {c.MoTa}"),
                    Route = $"/SmeUnitsCategories?code={Uri.EscapeDataString(c.MaLoai)}"
                }).ToListAsync(cancellationToken);
            ketQua.AddRange(items);
        }

        // 3. Sản phẩm & Giá bán
        if (CanQuet("SANPHAM"))
        {
            var query = db.SanPhamThucAn.AsNoTracking().Where(x => x.DangHoatDong);
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaSanPham, pattern) ||
                    EF.Functions.ILike(x.TenSanPham, pattern) ||
                    EF.Functions.ILike(x.ThuongHieu, pattern));

            var rows = await query.OrderBy(x => x.MaSanPham).Take(gioiHan)
                .Select(s => new { s.MaSanPham, s.TenSanPham, s.ThuongHieu, s.DoiTuongNuoi, s.GiaBan, s.DonViTinh })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(s => new GlobalCodeSearchResultDto
            {
                Code = s.MaSanPham,
                ModuleName = "2. Sản phẩm & Giá bán",
                Title = s.TenSanPham,
                Subtitle = $"{s.ThuongHieu} • {s.DoiTuongNuoi} • Giá bán: {s.GiaBan:N0} VND/{s.DonViTinh}",
                Route = $"/FeedMaster?code={Uri.EscapeDataString(s.MaSanPham)}"
            }));
        }

        // 4. Nhà cung cấp
        if (CanQuet("NCC"))
        {
            var query = db.NhaCungCap.AsNoTracking().Where(x => x.DangHoatDong);
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaNcc, pattern) ||
                    EF.Functions.ILike(x.TenCongTy, pattern) ||
                    EF.Functions.ILike(x.SoHopDong, pattern));

            var rows = await query.OrderBy(x => x.MaNcc).Take(gioiHan)
                .Select(s => new { s.MaNcc, s.TenCongTy, s.SoHopDong, s.NoPhaiTra })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(s => new GlobalCodeSearchResultDto
            {
                Code = s.MaNcc,
                ModuleName = "3. Đối tác — Nhà cung cấp (NCC)",
                Title = s.TenCongTy,
                Subtitle = $"HĐ: {(string.IsNullOrWhiteSpace(s.SoHopDong) ? "—" : s.SoHopDong)} • Nợ phải trả: {s.NoPhaiTra:N0} VND",
                Route = $"/SmePartners?code={Uri.EscapeDataString(s.MaNcc)}&tab=tabNhaCungCap"
            }));
        }

        // 5. Khách hàng
        if (CanQuet("KHACHHANG"))
        {
            var query = db.KhachHangPhanPhoi.AsNoTracking().AsQueryable();
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaKhachHang, pattern) ||
                    EF.Functions.ILike(x.TenKhachHang, pattern) ||
                    EF.Functions.ILike(x.SoZalo, pattern));

            var rows = await query.OrderBy(x => x.MaKhachHang).Take(gioiHan)
                .Select(c => new { c.MaKhachHang, c.TenKhachHang, c.NhomKhachHang, c.TuyenBanHang, c.CongNoHienTai })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(c => new GlobalCodeSearchResultDto
            {
                Code = c.MaKhachHang,
                ModuleName = "3. Đối tác — Khách hàng",
                Title = c.TenKhachHang,
                Subtitle = $"{c.NhomKhachHang} • Tuyến: {c.TuyenBanHang} • Công nợ: {c.CongNoHienTai:N0} VND",
                Route = $"/SmePartners?code={Uri.EscapeDataString(c.MaKhachHang)}&tab=tabKhachHang"
            }));
        }

        // 6. Công ty vận tải
        if (CanQuet("VANTAI"))
        {
            var query = db.CongTyVanTai.AsNoTracking().Where(x => x.DangHoatDong);
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaVanTai, pattern) ||
                    EF.Functions.ILike(x.TenCongTy, pattern) ||
                    EF.Functions.ILike(x.BienSoXe, pattern));

            var rows = await query.OrderBy(x => x.MaVanTai).Take(gioiHan)
                .Select(v => new { v.MaVanTai, v.TenCongTy, v.BienSoXe, v.TuyenChinh })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(v => new GlobalCodeSearchResultDto
            {
                Code = v.MaVanTai,
                ModuleName = "3. Đối tác — Công ty vận tải",
                Title = v.TenCongTy,
                Subtitle = $"Xe: {v.BienSoXe} • Tuyến: {v.TuyenChinh}",
                Route = $"/SmePartners?code={Uri.EscapeDataString(v.MaVanTai)}&tab=tabVanTai"
            }));
        }

        // 7. Phiếu nhập kho
        if (CanQuet("PHIEUNHAP"))
        {
            var query = db.PhieuNhapKho.AsNoTracking().Where(x => x.TrangThaiKho != "Đã xóa");
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaPhieuNhap, pattern) ||
                    EF.Functions.ILike(x.TenNcc, pattern) ||
                    EF.Functions.ILike(x.SoHoaDon, pattern));

            var rows = await query.OrderByDescending(x => x.NgayNhap).Take(gioiHan)
                .Select(p => new { p.MaPhieuNhap, p.TenNcc, p.NgayNhap, p.TrangThaiThanhToan, p.MaKho })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(p => new GlobalCodeSearchResultDto
            {
                Code = p.MaPhieuNhap,
                ModuleName = "4. Nhập hàng về kho",
                Title = p.TenNcc,
                Subtitle = $"{p.NgayNhap:dd/MM/yyyy} • Kho {p.MaKho} • {p.TrangThaiThanhToan}",
                Route = $"/SmeInbound?code={Uri.EscapeDataString(p.MaPhieuNhap)}"
            }));
        }

        // 8. Lô tồn kho (FEFO)
        if (CanQuet("TONKHO"))
        {
            var query = db.LoTonKho.AsNoTracking().AsQueryable();
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaLo, pattern) ||
                    EF.Functions.ILike(x.MaSanPham, pattern) ||
                    EF.Functions.ILike(x.TenSanPham, pattern));

            var rows = await query.OrderBy(x => x.HanSuDung).Take(gioiHan)
                .Select(l => new { l.MaLo, l.MaKho, l.MaSanPham, l.TenSanPham, l.SoLuongBao, l.HanSuDung })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(l => new GlobalCodeSearchResultDto
            {
                Code = l.MaLo,
                ModuleName = "5. Tồn kho & Hạn sử dụng",
                Title = $"{l.MaSanPham} — {l.TenSanPham}",
                Subtitle = $"Kho {l.MaKho} • Tồn: {l.SoLuongBao} bao • HSD: {l.HanSuDung:dd/MM/yyyy}",
                Route = $"/FeedInventory?code={Uri.EscapeDataString(l.MaLo)}"
            }));
        }

        // 9. Đơn bán hàng
        if (CanQuet("DONHANG"))
        {
            var query = db.DonBanHang.AsNoTracking().Where(x => x.TrangThai != "Đã xóa");
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaDonHang, pattern) ||
                    EF.Functions.ILike(x.TenKhachHang, pattern) ||
                    EF.Functions.ILike(x.MaKhachHang, pattern));

            var rows = await query.OrderByDescending(x => x.NgayDatHang).Take(gioiHan)
                .Select(o => new { o.MaDonHang, o.TenKhachHang, o.NgayDatHang, o.TrangThai, o.LoaiDonHang })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(o => new GlobalCodeSearchResultDto
            {
                Code = o.MaDonHang,
                ModuleName = "6. Bán hàng & Xuất kho",
                Title = o.TenKhachHang,
                Subtitle = $"{o.NgayDatHang:dd/MM/yyyy} • {o.LoaiDonHang} • {o.TrangThai}",
                Route = $"/FeedOrders?code={Uri.EscapeDataString(o.MaDonHang)}"
            }));
        }

        // 10. Hóa đơn Nhập / Xuất
        if (CanQuet("HOADON"))
        {
            var query = db.HoaDonMuaBan.AsNoTracking().AsQueryable();
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.SoHoaDon, pattern) ||
                    EF.Functions.ILike(x.TenDoiTac, pattern) ||
                    EF.Functions.ILike(x.MaChungTuGoc, pattern));

            var rows = await query.OrderByDescending(x => x.NgayHoaDon).Take(gioiHan)
                .Select(h => new { h.SoHoaDon, h.LoaiHoaDon, h.NgayHoaDon, h.TenDoiTac, h.TienHang, h.PhiVanTai, h.DaThanhToan })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(h =>
            {
                var tong = h.TienHang + h.PhiVanTai;
                var tt = h.DaThanhToan <= 0 ? "Chưa thanh toán" : h.DaThanhToan >= tong ? "Đã thanh toán" : "Thanh toán một phần";
                return new GlobalCodeSearchResultDto
                {
                    Code = h.SoHoaDon,
                    ModuleName = "7. Hóa đơn Nhập / Xuất",
                    Title = h.TenDoiTac,
                    Subtitle = $"{h.LoaiHoaDon} • {h.NgayHoaDon:dd/MM/yyyy} • Tổng: {tong:N0} VND • {tt}",
                    Route = $"/SmeInvoices?code={Uri.EscapeDataString(h.SoHoaDon)}"
                };
            }));
        }

        // 11. Chuyến xe giao hàng
        if (CanQuet("CHUYENXE"))
        {
            var query = db.ChuyenXeGiaoHang.AsNoTracking().Where(x => x.TrangThai != "Đã xóa");
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaChuyenXe, pattern) ||
                    EF.Functions.ILike(x.BienSoXe, pattern) ||
                    EF.Functions.ILike(x.TenTaiXe, pattern) ||
                    EF.Functions.ILike(x.DanhSachMaDonHang, pattern));

            var rows = await query.OrderByDescending(x => x.NgayGiaoHang).Take(gioiHan)
                .Select(t => new { t.MaChuyenXe, t.BienSoXe, t.TenTaiXe, t.TuyenDuong, t.DanhSachMaDonHang, t.TrangThai })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(t => new GlobalCodeSearchResultDto
            {
                Code = t.MaChuyenXe,
                ModuleName = "8. Điều phối & Phí vận tải",
                Title = t.TuyenDuong,
                Subtitle = $"{t.BienSoXe} • {t.TenTaiXe} • Đơn: {(string.IsNullOrWhiteSpace(t.DanhSachMaDonHang) ? "—" : t.DanhSachMaDonHang)} • {t.TrangThai}",
                Route = $"/FeedLogistics?code={Uri.EscapeDataString(t.MaChuyenXe)}"
            }));
        }

        // 12. Phiếu thu hộ COD
        if (CanQuet("COD"))
        {
            var query = db.PhieuThuHoCod.AsNoTracking().Where(x => x.TrangThai != "Đã xóa");
            if (coTuKhoa)
                query = query.Where(x =>
                    EF.Functions.ILike(x.MaPhieuCod, pattern) ||
                    EF.Functions.ILike(x.MaDonHang, pattern) ||
                    EF.Functions.ILike(x.TenKhachHang, pattern));

            var rows = await query.OrderByDescending(x => x.ThoiGianThu).Take(gioiHan)
                .Select(c => new { c.MaPhieuCod, c.MaDonHang, c.TenKhachHang, c.SoTien, c.TrangThai })
                .ToListAsync(cancellationToken);

            ketQua.AddRange(rows.Select(c => new GlobalCodeSearchResultDto
            {
                Code = c.MaPhieuCod,
                ModuleName = "9. Công nợ & Thu hộ COD",
                Title = c.TenKhachHang,
                Subtitle = $"Đơn: {(string.IsNullOrWhiteSpace(c.MaDonHang) ? "—" : c.MaDonHang)} • {c.SoTien:N0} VND • {c.TrangThai}",
                Route = $"/FeedDebtCod?code={Uri.EscapeDataString(c.MaPhieuCod)}"
            }));
        }

        return ketQua;
    }
}
