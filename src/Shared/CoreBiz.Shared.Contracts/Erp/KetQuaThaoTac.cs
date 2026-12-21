namespace CoreBiz.Shared.Contracts.Erp;

/// <summary>
/// Kết quả thao tác nghiệp vụ dùng chung (không dùng throw exception cho lỗi kiểm tra dữ liệu / ràng buộc cha-con).
/// </summary>
public class KetQuaThaoTac
{
    public bool ThanhCong { get; set; }
    public string ThongBao { get; set; } = string.Empty;

    public static KetQuaThaoTac Ok(string thongBao = "") => new() { ThanhCong = true, ThongBao = thongBao };
    public static KetQuaThaoTac Loi(string thongBao) => new() { ThanhCong = false, ThongBao = thongBao };
}

