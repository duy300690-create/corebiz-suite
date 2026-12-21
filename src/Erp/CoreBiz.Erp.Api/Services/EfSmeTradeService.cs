using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Data.Entities;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Services;

public class EfSmeTradeService(
    ErpDbContext db,
    IFeedDistributionService dichVuKhoPhanPhoi,
    ILogger<EfSmeTradeService> logger) : ISmeTradeService
{
    public async Task<IReadOnlyList<DonViTinhDto>> LayDanhSachDonViTinhAsync(CancellationToken cancellationToken = default)
    {
        return await db.DonViTinh.AsNoTracking()
            .OrderByDescending(u => u.LaDvtCoSo)
            .ThenBy(u => u.MaDvt)
            .Select(u => new DonViTinhDto
            {
                MaDvt = u.MaDvt,
                TenDvt = u.TenDvt,
                MaDvtCoSo = u.MaDvtCoSo,
                HeSoQuyDoi = u.HeSoQuyDoi,
                DienGiai = u.DienGiai,
                LaDvtCoSo = u.LaDvtCoSo,
                DangHoatDong = u.DangHoatDong
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<DonViTinhDto> LuuDonViTinhAsync(DonViTinhDto duLieu, CancellationToken cancellationToken = default)
    {
        var ma = duLieu.MaDvt.Trim().ToUpperInvariant();
        var hienCo = await db.DonViTinh.FirstOrDefaultAsync(x => x.MaDvt == ma, cancellationToken);
        if (hienCo is not null)
        {
            hienCo.TenDvt = duLieu.TenDvt.Trim();
            hienCo.MaDvtCoSo = duLieu.MaDvtCoSo.Trim().ToUpperInvariant();
            hienCo.HeSoQuyDoi = Math.Max(0.001m, duLieu.HeSoQuyDoi);
            hienCo.DienGiai = duLieu.DienGiai.Trim();
            hienCo.LaDvtCoSo = duLieu.LaDvtCoSo;
            hienCo.DangHoatDong = duLieu.DangHoatDong;
        }
        else
        {
            db.DonViTinh.Add(new DonViTinhEntity
            {
                MaDvt = ma,
                TenDvt = duLieu.TenDvt.Trim(),
                MaDvtCoSo = duLieu.MaDvtCoSo.Trim().ToUpperInvariant(),
                HeSoQuyDoi = Math.Max(0.001m, duLieu.HeSoQuyDoi),
                DienGiai = duLieu.DienGiai.Trim(),
                LaDvtCoSo = duLieu.LaDvtCoSo,
                DangHoatDong = duLieu.DangHoatDong
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        duLieu.MaDvt = ma;
        return duLieu;
    }

    public async Task<bool> XoaDonViTinhAsync(string maDvt, CancellationToken cancellationToken = default)
    {
        var muc = await db.DonViTinh.FirstOrDefaultAsync(x => x.MaDvt == maDvt, cancellationToken);
        if (muc is null || muc.LaDvtCoSo) return false;

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.LoaiSanPham
            .Where(c => c.DvtMacDinh == muc.MaDvt)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.DvtMacDinh, muc.MaDvtCoSo), cancellationToken);

        db.DonViTinh.Remove(muc);
        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<LoaiSanPhamDto>> LayDanhSachLoaiSanPhamAsync(CancellationToken cancellationToken = default)
    {
        return await db.LoaiSanPham.AsNoTracking()
            .OrderBy(c => c.MaLoai)
            .Select(c => new LoaiSanPhamDto
            {
                MaLoai = c.MaLoai,
                TenLoai = c.TenLoai,
                DvtMacDinh = c.DvtMacDinh,
                MoTa = c.MoTa,
                DangHoatDong = c.DangHoatDong
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<LoaiSanPhamDto> LuuLoaiSanPhamAsync(LoaiSanPhamDto duLieu, CancellationToken cancellationToken = default)
    {
        var ma = duLieu.MaLoai.Trim().ToUpperInvariant();
        var hienCo = await db.LoaiSanPham.FirstOrDefaultAsync(x => x.MaLoai == ma, cancellationToken);
        if (hienCo is not null)
        {
            hienCo.TenLoai = duLieu.TenLoai.Trim();
            hienCo.DvtMacDinh = duLieu.DvtMacDinh.Trim().ToUpperInvariant();
            hienCo.MoTa = duLieu.MoTa.Trim();
            hienCo.DangHoatDong = duLieu.DangHoatDong;
        }
        else
        {
            db.LoaiSanPham.Add(new LoaiSanPhamEntity
            {
                MaLoai = ma,
                TenLoai = duLieu.TenLoai.Trim(),
                DvtMacDinh = duLieu.DvtMacDinh.Trim().ToUpperInvariant(),
                MoTa = duLieu.MoTa.Trim(),
                DangHoatDong = duLieu.DangHoatDong
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        duLieu.MaLoai = ma;
        return duLieu;
    }

    public async Task<bool> XoaLoaiSanPhamAsync(string maLoai, CancellationToken cancellationToken = default)
    {
        var muc = await db.LoaiSanPham.FirstOrDefaultAsync(x => x.MaLoai == maLoai, cancellationToken);
        if (muc is null) return false;

        db.LoaiSanPham.Remove(muc);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<NhaCungCapDto>> LayDanhSachNhaCungCapAsync(CancellationToken cancellationToken = default)
    {
        return await db.NhaCungCap.AsNoTracking()
            .OrderBy(s => s.MaNcc)
            .Select(s => new NhaCungCapDto
            {
                MaNcc = s.MaNcc,
                TenCongTy = s.TenCongTy,
                MaSoThue = s.MaSoThue,
                SoDienThoai = s.SoDienThoai,
                NguoiLienHe = s.NguoiLienHe,
                DiaChi = s.DiaChi,
                SoHopDong = s.SoHopDong,
                NgayHetHanHopDong = s.NgayHetHanHopDong.HasValue ? s.NgayHetHanHopDong.Value.ToDateTime(TimeOnly.MinValue) : null,
                NoPhaiTra = s.NoPhaiTra,
                GhiChu = s.GhiChu,
                DangHoatDong = s.DangHoatDong
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<NhaCungCapDto> LuuNhaCungCapAsync(NhaCungCapDto duLieu, CancellationToken cancellationToken = default)
    {
        var count = await db.NhaCungCap.CountAsync(cancellationToken);
        var ma = string.IsNullOrWhiteSpace(duLieu.MaNcc) ? $"NCC-{count + 1:D3}" : duLieu.MaNcc.Trim().ToUpperInvariant();
        var hienCo = await db.NhaCungCap.FirstOrDefaultAsync(x => x.MaNcc == ma, cancellationToken);
        DateOnly? exp = duLieu.NgayHetHanHopDong.HasValue ? DateOnly.FromDateTime(duLieu.NgayHetHanHopDong.Value) : null;

        if (hienCo is not null)
        {
            hienCo.TenCongTy = duLieu.TenCongTy.Trim();
            hienCo.MaSoThue = duLieu.MaSoThue.Trim();
            hienCo.SoDienThoai = duLieu.SoDienThoai.Trim();
            hienCo.NguoiLienHe = duLieu.NguoiLienHe.Trim();
            hienCo.DiaChi = duLieu.DiaChi.Trim();
            hienCo.SoHopDong = duLieu.SoHopDong.Trim();
            hienCo.NgayHetHanHopDong = exp;
            hienCo.NoPhaiTra = duLieu.NoPhaiTra;
            hienCo.GhiChu = duLieu.GhiChu.Trim();
        }
        else
        {
            db.NhaCungCap.Add(new NhaCungCapEntity
            {
                MaNcc = ma,
                TenCongTy = duLieu.TenCongTy.Trim(),
                MaSoThue = duLieu.MaSoThue.Trim(),
                SoDienThoai = duLieu.SoDienThoai.Trim(),
                NguoiLienHe = duLieu.NguoiLienHe.Trim(),
                DiaChi = duLieu.DiaChi.Trim(),
                SoHopDong = duLieu.SoHopDong.Trim(),
                NgayHetHanHopDong = exp,
                NoPhaiTra = duLieu.NoPhaiTra,
                GhiChu = duLieu.GhiChu.Trim(),
                DangHoatDong = duLieu.DangHoatDong
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        duLieu.MaNcc = ma;
        return duLieu;
    }

    public async Task<bool> XoaNhaCungCapAsync(string maNcc, CancellationToken cancellationToken = default)
    {
        var muc = await db.NhaCungCap.FirstOrDefaultAsync(x => x.MaNcc == maNcc, cancellationToken);
        if (muc is null) return false;

        // Xóa đồng bộ cha - con tường minh trong Transaction ở tầng code
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

        var dsMaPhieu = await db.PhieuNhapKho
            .Where(p => p.MaNcc == muc.MaNcc)
            .Select(p => p.MaPhieuNhap)
            .ToListAsync(cancellationToken);

        if (dsMaPhieu.Count > 0)
        {
            await db.ChiTietPhieuNhapKho.Where(ct => dsMaPhieu.Contains(ct.MaPhieuNhap)).ExecuteDeleteAsync(cancellationToken);
            await db.PhieuNhapKho.Where(p => dsMaPhieu.Contains(p.MaPhieuNhap)).ExecuteDeleteAsync(cancellationToken);
        }

        await db.HoaDonMuaBan
            .Where(h => h.MaDoiTac == muc.MaNcc || dsMaPhieu.Contains(h.MaChungTuGoc))
            .ExecuteDeleteAsync(cancellationToken);

        db.NhaCungCap.Remove(muc);
        await db.SaveChangesAsync(cancellationToken);

        foreach (var maPhieu in dsMaPhieu)
        {
            await dichVuKhoPhanPhoi.DeleteLotsByPrefixAsync($"LOT-{maPhieu}-", cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        logger.LogInformation("Đã xóa NCC {MaNcc} và xóa đồng bộ {PhieuCount} phiếu nhập.", muc.MaNcc, dsMaPhieu.Count);
        return true;
    }

    public async Task<IReadOnlyList<CongTyVanTaiDto>> LayDanhSachVanTaiAsync(CancellationToken cancellationToken = default)
    {
        return await db.CongTyVanTai.AsNoTracking()
            .OrderBy(v => v.MaVanTai)
            .Select(v => new CongTyVanTaiDto
            {
                MaVanTai = v.MaVanTai,
                TenCongTy = v.TenCongTy,
                MaSoThue = v.MaSoThue,
                SoDienThoai = v.SoDienThoai,
                TenTaiXe = v.TenTaiXe,
                BienSoXe = v.BienSoXe,
                TuyenChinh = v.TuyenChinh,
                SoHopDong = v.SoHopDong,
                CuocMacDinh = v.CuocMacDinh,
                GhiChu = v.GhiChu,
                DangHoatDong = v.DangHoatDong
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CongTyVanTaiDto> LuuVanTaiAsync(CongTyVanTaiDto duLieu, CancellationToken cancellationToken = default)
    {
        var count = await db.CongTyVanTai.CountAsync(cancellationToken);
        var ma = string.IsNullOrWhiteSpace(duLieu.MaVanTai) ? $"VT-{count + 1:D3}" : duLieu.MaVanTai.Trim().ToUpperInvariant();
        var hienCo = await db.CongTyVanTai.FirstOrDefaultAsync(x => x.MaVanTai == ma, cancellationToken);

        if (hienCo is not null)
        {
            hienCo.TenCongTy = duLieu.TenCongTy.Trim();
            hienCo.MaSoThue = duLieu.MaSoThue.Trim();
            hienCo.SoDienThoai = duLieu.SoDienThoai.Trim();
            hienCo.TenTaiXe = duLieu.TenTaiXe.Trim();
            hienCo.BienSoXe = duLieu.BienSoXe.Trim();
            hienCo.TuyenChinh = duLieu.TuyenChinh.Trim();
            hienCo.SoHopDong = duLieu.SoHopDong.Trim();
            hienCo.CuocMacDinh = duLieu.CuocMacDinh;
            hienCo.GhiChu = duLieu.GhiChu.Trim();
        }
        else
        {
            db.CongTyVanTai.Add(new CongTyVanTaiEntity
            {
                MaVanTai = ma,
                TenCongTy = duLieu.TenCongTy.Trim(),
                MaSoThue = duLieu.MaSoThue.Trim(),
                SoDienThoai = duLieu.SoDienThoai.Trim(),
                TenTaiXe = duLieu.TenTaiXe.Trim(),
                BienSoXe = duLieu.BienSoXe.Trim(),
                TuyenChinh = duLieu.TuyenChinh.Trim(),
                SoHopDong = duLieu.SoHopDong.Trim(),
                CuocMacDinh = duLieu.CuocMacDinh,
                GhiChu = duLieu.GhiChu.Trim(),
                DangHoatDong = duLieu.DangHoatDong
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        duLieu.MaVanTai = ma;
        return duLieu;
    }

    public async Task<bool> XoaVanTaiAsync(string maVanTai, CancellationToken cancellationToken = default)
    {
        var muc = await db.CongTyVanTai.FirstOrDefaultAsync(x => x.MaVanTai == maVanTai, cancellationToken);
        if (muc is null) return false;

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.PhieuNhapKho
            .Where(p => p.MaVanTai == muc.MaVanTai)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.MaVanTai, string.Empty)
                .SetProperty(p => p.TenVanTai, "(Đã xóa đơn vị vận tải)"), cancellationToken);

        db.CongTyVanTai.Remove(muc);
        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<PhieuNhapKhoDto>> LayDanhSachPhieuNhapAsync(CancellationToken cancellationToken = default)
    {
        var list = await db.PhieuNhapKho.AsNoTracking()
            .OrderByDescending(p => p.NgayNhap)
            .ToListAsync(cancellationToken);

        var maPhieuList = list.Select(p => p.MaPhieuNhap).ToList();
        var linesByReceipt = (await db.ChiTietPhieuNhapKho.AsNoTracking()
                .Where(ct => maPhieuList.Contains(ct.MaPhieuNhap))
                .ToListAsync(cancellationToken))
            .GroupBy(ct => ct.MaPhieuNhap, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        return list.Select(p => new PhieuNhapKhoDto
        {
            MaPhieuNhap = p.MaPhieuNhap,
            NgayNhap = p.NgayNhap.ToDateTime(TimeOnly.MinValue),
            MaNcc = p.MaNcc,
            TenNcc = p.TenNcc,
            SoHopDong = p.SoHopDong,
            MaVanTai = p.MaVanTai,
            TenVanTai = p.TenVanTai,
            PhiVanTai = p.PhiVanTai,
            MaKho = p.MaKho,
            SoHoaDon = p.SoHoaDon,
            TrangThaiKho = p.TrangThaiKho,
            TrangThaiThanhToan = p.TrangThaiThanhToan,
            GhiChu = p.GhiChu,
            DanhSachHang = linesByReceipt.GetValueOrDefault(p.MaPhieuNhap, []).Select(l => new DongPhieuNhapDto
            {
                MaSanPham = l.MaSanPham,
                TenSanPham = l.TenSanPham,
                DvtGiaoDich = l.DvtGiaoDich,
                SoLuongGiaoDich = l.SoLuongGiaoDich,
                HeSoQuyDoi = l.HeSoQuyDoi,
                DvtCoSo = l.DvtCoSo,
                DonGiaVnd = l.DonGiaVnd
            }).ToList()
        }).ToList();
    }

    public async Task<PhieuNhapKhoDto> TaoPhieuNhapKhoAsync(PhieuNhapKhoDto duLieu, CancellationToken cancellationToken = default)
    {
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

        // Kiểm tra ràng buộc khóa ngoại ở tầng code
        var nhaCungCap = await db.NhaCungCap.FirstOrDefaultAsync(s => s.MaNcc == duLieu.MaNcc, cancellationToken)
            ?? throw new KeyNotFoundException($"Không tìm thấy nhà cung cấp mã '{duLieu.MaNcc}'.");

        var soThuTu = await db.PhieuNhapKho.CountAsync(cancellationToken) + 1;
        duLieu.MaPhieuNhap = string.IsNullOrWhiteSpace(duLieu.MaPhieuNhap) ? $"PNK-2026-{soThuTu:D3}" : duLieu.MaPhieuNhap.Trim().ToUpperInvariant();
        duLieu.SoHoaDon = string.IsNullOrWhiteSpace(duLieu.SoHoaDon) ? $"HDN-2026-{soThuTu:D3}" : duLieu.SoHoaDon.Trim().ToUpperInvariant();
        if (duLieu.NgayNhap == default) duLieu.NgayNhap = DateTime.Today;

        var ngayNhap = DateOnly.FromDateTime(duLieu.NgayNhap);

        db.PhieuNhapKho.Add(new PhieuNhapKhoEntity
        {
            MaPhieuNhap = duLieu.MaPhieuNhap,
            NgayNhap = ngayNhap,
            MaNcc = duLieu.MaNcc,
            TenNcc = duLieu.TenNcc,
            SoHopDong = duLieu.SoHopDong,
            MaVanTai = duLieu.MaVanTai,
            TenVanTai = duLieu.TenVanTai,
            PhiVanTai = duLieu.PhiVanTai,
            MaKho = duLieu.MaKho,
            SoHoaDon = duLieu.SoHoaDon,
            TrangThaiKho = duLieu.TrangThaiKho,
            TrangThaiThanhToan = duLieu.TrangThaiThanhToan,
            GhiChu = duLieu.GhiChu
        });

        db.ChiTietPhieuNhapKho.AddRange(duLieu.DanhSachHang.Select(d => new ChiTietPhieuNhapKhoEntity
        {
            MaPhieuNhap = duLieu.MaPhieuNhap,
            MaSanPham = d.MaSanPham,
            TenSanPham = d.TenSanPham,
            DvtGiaoDich = d.DvtGiaoDich,
            SoLuongGiaoDich = d.SoLuongGiaoDich,
            HeSoQuyDoi = d.HeSoQuyDoi,
            DvtCoSo = d.DvtCoSo,
            DonGiaVnd = d.DonGiaVnd
        }));

        db.HoaDonMuaBan.Add(new HoaDonMuaBanEntity
        {
            SoHoaDon = duLieu.SoHoaDon,
            LoaiHoaDon = "Hóa đơn Nhập",
            NgayHoaDon = ngayNhap,
            MaChungTuGoc = duLieu.MaPhieuNhap,
            MaDoiTac = duLieu.MaNcc,
            TenDoiTac = duLieu.TenNcc,
            SoHopDong = duLieu.SoHopDong,
            TenVanTai = duLieu.TenVanTai,
            TienHang = duLieu.TongTienHang,
            PhiVanTai = duLieu.PhiVanTai,
            DaThanhToan = 0m,
            GhiChu = $"Tự động tạo từ phiếu nhập {duLieu.MaPhieuNhap}"
        });

        nhaCungCap.NoPhaiTra += duLieu.TongTienHang;
        await db.SaveChangesAsync(cancellationToken);

        foreach (var dong in duLieu.DanhSachHang)
        {
            var soBao = (int)Math.Max(1, Math.Round(dong.SoLuongCoSo / 25m));
            await dichVuKhoPhanPhoi.CreateLotAsync(new FeedWarehouseLotDto
            {
                LotCode = $"LOT-{duLieu.MaPhieuNhap}-{dong.MaSanPham}",
                WarehouseCode = duLieu.MaKho,
                Sku = dong.MaSanPham,
                ProductName = dong.TenSanPham,
                WeightKgPerUnit = 25m,
                QuantityBags = soBao,
                ManufactureDate = duLieu.NgayNhap,
                ExpiryDate = duLieu.NgayNhap.AddDays(90)
            }, cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        return duLieu;
    }

    public async Task<bool> XoaPhieuNhapKhoAsync(string maPhieuNhap, CancellationToken cancellationToken = default)
    {
        var muc = await db.PhieuNhapKho.FirstOrDefaultAsync(x => x.MaPhieuNhap == maPhieuNhap, cancellationToken);
        if (muc is null) return false;

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        var lines = await db.ChiTietPhieuNhapKho.AsNoTracking()
            .Where(ct => ct.MaPhieuNhap == muc.MaPhieuNhap)
            .ToListAsync(cancellationToken);
        var tongTienHang = lines.Sum(l => Math.Round(l.SoLuongGiaoDich * l.DonGiaVnd, 0));

        await db.ChiTietPhieuNhapKho.Where(ct => ct.MaPhieuNhap == muc.MaPhieuNhap).ExecuteDeleteAsync(cancellationToken);
        await db.HoaDonMuaBan
            .Where(h => h.MaChungTuGoc == muc.MaPhieuNhap || h.SoHoaDon == muc.SoHoaDon)
            .ExecuteDeleteAsync(cancellationToken);
        db.PhieuNhapKho.Remove(muc);

        var nhaCungCap = await db.NhaCungCap.FirstOrDefaultAsync(s => s.MaNcc == muc.MaNcc, cancellationToken);
        if (nhaCungCap is not null)
            nhaCungCap.NoPhaiTra = Math.Max(0m, nhaCungCap.NoPhaiTra - tongTienHang);

        await db.SaveChangesAsync(cancellationToken);
        await dichVuKhoPhanPhoi.DeleteLotsByPrefixAsync($"LOT-{muc.MaPhieuNhap}-", cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<HoaDonMuaBanDto>> LayDanhSachHoaDonAsync(CancellationToken cancellationToken = default)
    {
        return await db.HoaDonMuaBan.AsNoTracking()
            .OrderByDescending(h => h.NgayHoaDon)
            .Select(h => ToHoaDonDto(h))
            .ToListAsync(cancellationToken);
    }

    public async Task<HoaDonMuaBanDto> TaoHoaDonAsync(HoaDonMuaBanDto duLieu, CancellationToken cancellationToken = default)
    {
        var count = await db.HoaDonMuaBan.CountAsync(cancellationToken);
        var tienTo = duLieu.LoaiHoaDon.Contains("Nhập") ? "HDN" : "HDX";
        duLieu.SoHoaDon = string.IsNullOrWhiteSpace(duLieu.SoHoaDon) ? $"{tienTo}-2026-{count + 1:D3}" : duLieu.SoHoaDon.Trim().ToUpperInvariant();
        if (duLieu.NgayHoaDon == default) duLieu.NgayHoaDon = DateTime.Today;

        var entity = new HoaDonMuaBanEntity
        {
            SoHoaDon = duLieu.SoHoaDon,
            LoaiHoaDon = duLieu.LoaiHoaDon,
            NgayHoaDon = DateOnly.FromDateTime(duLieu.NgayHoaDon),
            MaChungTuGoc = duLieu.MaChungTuGoc,
            MaDoiTac = duLieu.MaDoiTac,
            TenDoiTac = duLieu.TenDoiTac,
            SoHopDong = duLieu.SoHopDong,
            TenVanTai = duLieu.TenVanTai,
            TienHang = duLieu.TienHang,
            PhiVanTai = duLieu.PhiVanTai,
            DaThanhToan = duLieu.DaThanhToan,
            GhiChu = duLieu.GhiChu
        };

        db.HoaDonMuaBan.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ToHoaDonDto(entity);
    }

    public async Task<HoaDonMuaBanDto?> GhiNhanThanhToanHoaDonAsync(string soHoaDon, decimal soTien, CancellationToken cancellationToken = default)
    {
        var hoaDon = await db.HoaDonMuaBan.FirstOrDefaultAsync(x => x.SoHoaDon == soHoaDon, cancellationToken);
        if (hoaDon is null) return null;

        var tongCong = hoaDon.TienHang + hoaDon.PhiVanTai;
        hoaDon.DaThanhToan = Math.Min(tongCong, hoaDon.DaThanhToan + Math.Max(0m, soTien));

        var dto = ToHoaDonDto(hoaDon);
        var phieuNhap = await db.PhieuNhapKho.FirstOrDefaultAsync(r => r.SoHoaDon == soHoaDon, cancellationToken);
        if (phieuNhap is not null) phieuNhap.TrangThaiThanhToan = dto.TrangThaiThanhToan;

        await db.SaveChangesAsync(cancellationToken);
        return dto;
    }

    public async Task<int> XoaHoaDonTheoChungTuHoacDoiTacAsync(string? maChungTuGoc, string? maDoiTac, string? tenDoiTac, CancellationToken cancellationToken = default)
    {
        return await db.HoaDonMuaBan
            .Where(h =>
                (!string.IsNullOrWhiteSpace(maChungTuGoc) && h.MaChungTuGoc == maChungTuGoc) ||
                (!string.IsNullOrWhiteSpace(maDoiTac) && h.MaDoiTac == maDoiTac) ||
                (!string.IsNullOrWhiteSpace(tenDoiTac) && h.TenDoiTac == tenDoiTac))
            .ExecuteDeleteAsync(cancellationToken);
    }

    public void ResetData()
    {
        // Không xóa dữ liệu trên PostgreSQL thật khi bấm Reset Demo
    }

    private static HoaDonMuaBanDto ToHoaDonDto(HoaDonMuaBanEntity h) => new()
    {
        SoHoaDon = h.SoHoaDon,
        LoaiHoaDon = h.LoaiHoaDon,
        NgayHoaDon = h.NgayHoaDon.ToDateTime(TimeOnly.MinValue),
        MaChungTuGoc = h.MaChungTuGoc,
        MaDoiTac = h.MaDoiTac,
        TenDoiTac = h.TenDoiTac,
        SoHopDong = h.SoHopDong,
        TenVanTai = h.TenVanTai,
        TienHang = h.TienHang,
        PhiVanTai = h.PhiVanTai,
        DaThanhToan = h.DaThanhToan,
        GhiChu = h.GhiChu
    };
}
