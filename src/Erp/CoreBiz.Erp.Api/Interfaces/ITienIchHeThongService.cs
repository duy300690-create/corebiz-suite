using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

/// <summary>
/// Dịch vụ tiện ích hệ thống: Nhật ký thao tác (lọc ngày & phân trang DB), Cảnh báo vận hành, Thùng rác & Khôi phục.
/// </summary>
public interface ITienIchHeThongService
{
    Task<KetQuaNhatKyPhanTrangDto> LayNhatKyPhanTrangAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        string? phanHe,
        string? tuKhoa,
        int trang = 1,
        int kichThuocTrang = 20,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CanhBaoHeThongDto>> LayDanhSachCanhBaoAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BanGhiDaXoaDto>> LayDanhSachThungRacAsync(CancellationToken cancellationToken = default);

    Task<KetQuaThaoTac> KhoiPhucBanGhiAsync(string loaiBang, string maBanGhi, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PhienBanLichSuDto>> LayLichSuPhienBanAsync(string loaiBang, string maBanGhi, CancellationToken cancellationToken = default);
}

