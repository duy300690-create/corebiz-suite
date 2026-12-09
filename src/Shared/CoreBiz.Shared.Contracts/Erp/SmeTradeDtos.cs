namespace CoreBiz.Shared.Contracts.Erp;

// =========================================================================
// MÔ HÌNH DỮ LIỆU ERP THƯƠNG MẠI / PHÂN PHỐI CHO DOANH NGHIỆP VỪA VÀ NHỎ
// Tiền tệ chuẩn: VND | Không phí hải quan | Có phí vận tải & quy đổi ĐVT
// =========================================================================

public class DonViTinhDto
{
    public string MaDvt { get; set; } = string.Empty;
    public string TenDvt { get; set; } = string.Empty;
    public string MaDvtCoSo { get; set; } = "KG";
    public decimal HeSoQuyDoi { get; set; } = 1m;
    public string DienGiai { get; set; } = string.Empty;
    public bool LaDvtCoSo { get; set; }
    public bool DangHoatDong { get; set; } = true;
}

public class LoaiSanPhamDto
{
    public string MaLoai { get; set; } = string.Empty;
    public string TenLoai { get; set; } = string.Empty;
    public string DvtMacDinh { get; set; } = "KG";
    public string MoTa { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; } = true;
}

public class NhaCungCapDto
{
    public string MaNcc { get; set; } = string.Empty;
    public string TenCongTy { get; set; } = string.Empty;
    public string MaSoThue { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string NguoiLienHe { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public DateTime? NgayHetHanHopDong { get; set; }
    public decimal NoPhaiTra { get; set; }
    public string GhiChu { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; } = true;
}

public class CongTyVanTaiDto
{
    public string MaVanTai { get; set; } = string.Empty;
    public string TenCongTy { get; set; } = string.Empty;
    public string MaSoThue { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string TenTaiXe { get; set; } = string.Empty;
    public string BienSoXe { get; set; } = string.Empty;
    public string TuyenChinh { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public decimal CuocMacDinh { get; set; }
    public string GhiChu { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; } = true;
}

public class DongPhieuNhapDto
{
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string DvtGiaoDich { get; set; } = "BAO25";
    public decimal SoLuongGiaoDich { get; set; }
    public decimal HeSoQuyDoi { get; set; } = 25m;
    public string DvtCoSo { get; set; } = "KG";
    public decimal DonGiaVnd { get; set; }

    public decimal SoLuongCoSo => Math.Round(SoLuongGiaoDich * HeSoQuyDoi, 2);
    public decimal ThanhTien => Math.Round(SoLuongGiaoDich * DonGiaVnd, 0);
}

public class PhieuNhapKhoDto
{
    public string MaPhieuNhap { get; set; } = string.Empty;
    public DateTime NgayNhap { get; set; } = DateTime.Today;
    public string MaNcc { get; set; } = string.Empty;
    public string TenNcc { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public string MaVanTai { get; set; } = string.Empty;
    public string TenVanTai { get; set; } = string.Empty;
    public decimal PhiVanTai { get; set; }
    public string MaKho { get; set; } = "KHO-CHINH";
    public string SoHoaDon { get; set; } = string.Empty;
    public string TrangThaiKho { get; set; } = "Đã nhập kho";
    public string TrangThaiThanhToan { get; set; } = "Chưa thanh toán";
    public string GhiChu { get; set; } = string.Empty;
    public List<DongPhieuNhapDto> DanhSachHang { get; set; } = [];

    public decimal TongTienHang => DanhSachHang.Sum(x => x.ThanhTien);
    public decimal TongSoLuongCoSo => DanhSachHang.Sum(x => x.SoLuongCoSo);
    public decimal TongThanhToan => TongTienHang + PhiVanTai;
}

public class HoaDonMuaBanDto
{
    public string SoHoaDon { get; set; } = string.Empty;
    public string LoaiHoaDon { get; set; } = "Hóa đơn Xuất"; // "Hóa đơn Nhập" | "Hóa đơn Xuất"
    public DateTime NgayHoaDon { get; set; } = DateTime.Today;
    public string MaChungTuGoc { get; set; } = string.Empty;
    public string MaDoiTac { get; set; } = string.Empty;
    public string TenDoiTac { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public string TenVanTai { get; set; } = string.Empty;
    public decimal TienHang { get; set; }
    public decimal PhiVanTai { get; set; }
    public decimal DaThanhToan { get; set; }
    public string GhiChu { get; set; } = string.Empty;

    public decimal TongCong => TienHang + PhiVanTai;
    public decimal ConNo => Math.Max(0m, TongCong - DaThanhToan);
    public string TrangThaiThanhToan => DaThanhToan <= 0
        ? "Chưa thanh toán"
        : DaThanhToan >= TongCong
            ? "Đã thanh toán"
            : "Thanh toán một phần";
}
