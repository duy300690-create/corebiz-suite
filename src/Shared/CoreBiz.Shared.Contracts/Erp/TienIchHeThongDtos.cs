namespace CoreBiz.Shared.Contracts.Erp;

/// <summary>
/// Cảnh báo vận hành hiển thị trên chuông thông báo Topbar (tồn kho, hạn sử dụng, công nợ, đơn chờ duyệt).
/// </summary>
public class CanhBaoHeThongDto
{
    public string LoaiCanhBao { get; set; } = string.Empty;
    public string MucDo { get; set; } = "warning"; // danger | warning | info
    public string MaLienQuan { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string ChiTiet { get; set; } = string.Empty;
    public string DuongDan { get; set; } = "/";
}

/// <summary>
/// Bản ghi đã xóa mềm hiển thị trong Thùng rác để khôi phục.
/// </summary>
public class BanGhiDaXoaDto
{
    public string LoaiBang { get; set; } = string.Empty;
    public string TenPhanHe { get; set; } = string.Empty;
    public string MaBanGhi { get; set; } = string.Empty;
    public string TenHienThi { get; set; } = string.Empty;
    public string GhiChu { get; set; } = string.Empty;
}

/// <summary>
/// Kết quả phân trang Nhật ký thao tác hệ thống.
/// </summary>
public class KetQuaNhatKyPhanTrangDto
{
    public List<AuditLogDto> DanhSach { get; set; } = [];
    public int TongSoDong { get; set; }
    public int TrangHienTai { get; set; } = 1;
    public int KichThuocTrang { get; set; } = 20;
    public int TongSoTrang => KichThuocTrang <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)TongSoDong / KichThuocTrang));
    public List<string> DanhSachPhanHe { get; set; } = [];
}

/// <summary>
/// Một dòng phiên bản lịch sử của Sản phẩm (đơn giá/quy cách) hoặc Đơn vị tính (hệ số quy đổi).
/// </summary>
public class PhienBanLichSuDto
{
    public string KhoaBanGhi { get; set; } = string.Empty;
    public string MaBanGhi { get; set; } = string.Empty;
    public string TenHienThi { get; set; } = string.Empty;
    public DateTime NgayHieuLuc { get; set; }
    public bool DangHieuLuc { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string ThongSoChinh { get; set; } = string.Empty;
    public string GhiChu { get; set; } = string.Empty;
}

