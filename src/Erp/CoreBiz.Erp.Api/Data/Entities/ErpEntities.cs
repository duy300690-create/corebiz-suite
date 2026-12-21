namespace CoreBiz.Erp.Api.Data.Entities;

public class DonViTinhEntity : BaseEntity
{
    public string MaDvt { get; set; } = string.Empty;
    public string TenDvt { get; set; } = string.Empty;
    public string MaDvtCoSo { get; set; } = "KG";
    public decimal HeSoQuyDoi { get; set; } = 1m;
    public string DienGiai { get; set; } = string.Empty;
    public bool LaDvtCoSo { get; set; }
    public bool DangHoatDong { get; set; } = true;
    public bool LaBanLichSu { get; set; }
    public DateTimeOffset NgayHieuLuc { get; set; } = DateTimeOffset.UtcNow;
}

public class LoaiSanPhamEntity : BaseEntity
{
    public string MaLoai { get; set; } = string.Empty;
    public string TenLoai { get; set; } = string.Empty;
    public string DvtMacDinh { get; set; } = "KG";
    public string MoTa { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; } = true;
}

public class NhaCungCapEntity : BaseEntity
{
    public string MaNcc { get; set; } = string.Empty;
    public string TenCongTy { get; set; } = string.Empty;
    public string MaSoThue { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string NguoiLienHe { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public DateOnly? NgayHetHanHopDong { get; set; }
    public decimal NoPhaiTra { get; set; }
    public string GhiChu { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; } = true;
}

public class CongTyVanTaiEntity : BaseEntity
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

public class SanPhamThucAnEntity : BaseEntity
{
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string MaLoai { get; set; } = "TA-TOM";
    public string ThuongHieu { get; set; } = string.Empty;
    public string DoiTuongNuoi { get; set; } = string.Empty;
    public string DonViTinh { get; set; } = "Bao";
    public string MaDvtCoSo { get; set; } = "KG";
    public decimal TrongLuongKg { get; set; } = 25m;
    public string SoHopDong { get; set; } = string.Empty;
    public string ThongTinChiTiet { get; set; } = string.Empty;
    public bool LaPhiCam { get; set; }
    public string CoVien { get; set; } = string.Empty;
    public decimal DoDamPhanTram { get; set; }
    public decimal GiaVon { get; set; }
    public decimal GiaBan { get; set; }
    public int TonToiThieuBao { get; set; } = 50;
    public bool DangHoatDong { get; set; } = true;
    public bool LaBanLichSu { get; set; }
    public DateTimeOffset NgayHieuLuc { get; set; } = DateTimeOffset.UtcNow;
}

public class KhachHangPhanPhoiEntity : BaseEntity
{
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenKhachHang { get; set; } = string.Empty;
    public string MaSoThue { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string NhomKhachHang { get; set; } = "Đại lý";
    public string SoZalo { get; set; } = string.Empty;
    public string TuyenBanHang { get; set; } = string.Empty;
    public string NhanVienPhuTrach { get; set; } = string.Empty;
    public string NhomGia { get; set; } = "Giá Đại lý C1";
    public decimal HanMucCongNo { get; set; }
    public decimal CongNoHienTai { get; set; }
    public int SoNgayNo { get; set; } = 30;
    public int SoNgayQuaHan { get; set; }
    public string[] DanhSachMaAo { get; set; } = [];
}

public class LoTonKhoEntity : BaseEntity
{
    public string MaLo { get; set; } = string.Empty;
    public string MaKho { get; set; } = "KHO-CHINH";
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public decimal TrongLuongKg { get; set; } = 25m;
    public bool LaPhiCam { get; set; }
    public int SoLuongBao { get; set; }
    public DateOnly NgaySanXuat { get; set; }
    public DateOnly HanSuDung { get; set; }
}

public class DonBanHangEntity : BaseEntity
{
    public string MaDonHang { get; set; } = string.Empty;
    public string LoaiDonHang { get; set; } = "Bán từ kho";
    public DateOnly NgayDatHang { get; set; }
    public string MaKhachHang { get; set; } = string.Empty;
    public string TenKhachHang { get; set; } = string.Empty;
    public string MaAoNuoi { get; set; } = string.Empty;
    public string TenNhaMay { get; set; } = string.Empty;
    public string MaKho { get; set; } = "KHO-CHINH";
    public string BienSoXe { get; set; } = string.Empty;
    public decimal PhiVanChuyen { get; set; }
    public bool CoHoaDonNhaMay { get; set; }
    public bool VuotHanMucCongNo { get; set; }
    public string TrangThai { get; set; } = "Đã duyệt";
    public string GhiChu { get; set; } = string.Empty;
}

public class ChiTietDonBanHangEntity : BaseEntity
{
    public string MaDonHang { get; set; } = string.Empty;
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public int SoLuongBao { get; set; }
    public decimal TrongLuongKg { get; set; } = 25m;
    public bool LaPhiCam { get; set; }
    public decimal DonGia { get; set; }
    public decimal ChietKhauTrucTiepMoiBao { get; set; }
    public bool LaHangTang { get; set; }
}

public class PhieuThuHoCodEntity : BaseEntity
{
    public string MaPhieuCod { get; set; } = string.Empty;
    public string MaDonHang { get; set; } = string.Empty;
    public string TenKhachHang { get; set; } = string.Empty;
    public string NguoiThuTien { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public DateTimeOffset ThoiGianThu { get; set; } = DateTimeOffset.UtcNow;
    public string TrangThai { get; set; } = "Tài xế đang giữ";
}

public class ChuyenXeGiaoHangEntity : BaseEntity
{
    public string MaChuyenXe { get; set; } = string.Empty;
    public DateOnly NgayGiaoHang { get; set; }
    public string LoaiPhuongTien { get; set; } = "Xe tải 8 tấn";
    public string BienSoXe { get; set; } = string.Empty;
    public string TenTaiXe { get; set; } = string.Empty;
    public string TuyenDuong { get; set; } = string.Empty;
    public decimal TaiTrongToiDaTan { get; set; } = 8m;
    public decimal TaiTrongDaXepTan { get; set; }
    public string DanhSachMaDonHang { get; set; } = string.Empty;
    public decimal ChiPhiVanTai { get; set; }
    public decimal DonGiaBocXepMoiTan { get; set; } = 35_000m;
    public bool DaXacNhanEpod { get; set; }
    public string TrangThai { get; set; } = "Đang giao";
}

public class PhieuNhapKhoEntity : BaseEntity
{
    public string MaPhieuNhap { get; set; } = string.Empty;
    public DateOnly NgayNhap { get; set; }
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
}

public class ChiTietPhieuNhapKhoEntity : BaseEntity
{
    public string MaPhieuNhap { get; set; } = string.Empty;
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string DvtGiaoDich { get; set; } = "BAO25";
    public decimal SoLuongGiaoDich { get; set; }
    public decimal HeSoQuyDoi { get; set; } = 25m;
    public string DvtCoSo { get; set; } = "KG";
    public decimal DonGiaVnd { get; set; }
}

public class HoaDonMuaBanEntity : BaseEntity
{
    public string SoHoaDon { get; set; } = string.Empty;
    public string LoaiHoaDon { get; set; } = "Hóa đơn Xuất";
    public DateOnly NgayHoaDon { get; set; }
    public string MaChungTuGoc { get; set; } = string.Empty;
    public string MaDoiTac { get; set; } = string.Empty;
    public string TenDoiTac { get; set; } = string.Empty;
    public string SoHopDong { get; set; } = string.Empty;
    public string TenVanTai { get; set; } = string.Empty;
    public decimal TienHang { get; set; }
    public decimal PhiVanTai { get; set; }
    public decimal DaThanhToan { get; set; }
    public string GhiChu { get; set; } = string.Empty;
}

public class KhoaKyKeToanEntity : BaseEntity
{
    public bool DaKhoaSo { get; set; } = true;
    public string KhoaDenKy { get; set; } = "2026-11";
    public string NguoiCapNhat { get; set; } = "Giám đốc";
    public DateTimeOffset ThoiGianCapNhat { get; set; } = DateTimeOffset.UtcNow;
}

public class NhatKyHeThongEntity : BaseEntity
{
    public DateTimeOffset ThoiGian { get; set; } = DateTimeOffset.UtcNow;
    public string NguoiThucHien { get; set; } = "Admin";
    public string PhanHe { get; set; } = string.Empty;
    public string HanhDong { get; set; } = string.Empty;
    public string ChiTiet { get; set; } = string.Empty;
}
