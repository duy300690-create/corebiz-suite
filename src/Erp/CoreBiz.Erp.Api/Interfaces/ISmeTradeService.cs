using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ISmeTradeService
{
    // 1. Đơn vị tính & Quy đổi
    Task<IReadOnlyList<DonViTinhDto>> LayDanhSachDonViTinhAsync(CancellationToken cancellationToken = default);
    Task<DonViTinhDto> LuuDonViTinhAsync(DonViTinhDto duLieu, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> XoaDonViTinhAsync(string maDvt, CancellationToken cancellationToken = default);

    // 2. Loại sản phẩm
    Task<IReadOnlyList<LoaiSanPhamDto>> LayDanhSachLoaiSanPhamAsync(CancellationToken cancellationToken = default);
    Task<LoaiSanPhamDto> LuuLoaiSanPhamAsync(LoaiSanPhamDto duLieu, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> XoaLoaiSanPhamAsync(string maLoai, CancellationToken cancellationToken = default);

    // 3. Công ty đầu vào (Nhà cung cấp)
    Task<IReadOnlyList<NhaCungCapDto>> LayDanhSachNhaCungCapAsync(CancellationToken cancellationToken = default);
    Task<NhaCungCapDto> LuuNhaCungCapAsync(NhaCungCapDto duLieu, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> XoaNhaCungCapAsync(string maNcc, CancellationToken cancellationToken = default);

    // 4. Công ty vận tải
    Task<IReadOnlyList<CongTyVanTaiDto>> LayDanhSachVanTaiAsync(CancellationToken cancellationToken = default);
    Task<CongTyVanTaiDto> LuuVanTaiAsync(CongTyVanTaiDto duLieu, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> XoaVanTaiAsync(string maVanTai, CancellationToken cancellationToken = default);

    // 5. Nhập hàng về kho (VND + Phí vận tải, không hải quan)
    Task<IReadOnlyList<PhieuNhapKhoDto>> LayDanhSachPhieuNhapAsync(CancellationToken cancellationToken = default);
    Task<PhieuNhapKhoDto> TaoPhieuNhapKhoAsync(PhieuNhapKhoDto duLieu, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> XoaPhieuNhapKhoAsync(string maPhieuNhap, CancellationToken cancellationToken = default);

    // 6. Hóa đơn Nhập / Xuất (VND + Phí vận tải)
    Task<IReadOnlyList<HoaDonMuaBanDto>> LayDanhSachHoaDonAsync(CancellationToken cancellationToken = default);
    Task<HoaDonMuaBanDto> TaoHoaDonAsync(HoaDonMuaBanDto duLieu, CancellationToken cancellationToken = default);
    Task<HoaDonMuaBanDto?> GhiNhanThanhToanHoaDonAsync(string soHoaDon, decimal soTien, CancellationToken cancellationToken = default);
    Task<int> XoaHoaDonTheoChungTuHoacDoiTacAsync(string? maChungTuGoc, string? maDoiTac, string? tenDoiTac, CancellationToken cancellationToken = default);

    void ResetData();
}
