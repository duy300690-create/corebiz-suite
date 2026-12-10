using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ISmeTradeService
{
    // 1. Đơn vị tính & Quy đổi
    Task<IReadOnlyList<DonViTinhDto>> LayDanhSachDonViTinhAsync();
    Task<DonViTinhDto> LuuDonViTinhAsync(DonViTinhDto duLieu);
    Task<bool> XoaDonViTinhAsync(string maDvt);

    // 2. Loại sản phẩm
    Task<IReadOnlyList<LoaiSanPhamDto>> LayDanhSachLoaiSanPhamAsync();
    Task<LoaiSanPhamDto> LuuLoaiSanPhamAsync(LoaiSanPhamDto duLieu);
    Task<bool> XoaLoaiSanPhamAsync(string maLoai);

    // 3. Công ty đầu vào (Nhà cung cấp)
    Task<IReadOnlyList<NhaCungCapDto>> LayDanhSachNhaCungCapAsync();
    Task<NhaCungCapDto> LuuNhaCungCapAsync(NhaCungCapDto duLieu);
    Task<bool> XoaNhaCungCapAsync(string maNcc);

    // 4. Công ty vận tải
    Task<IReadOnlyList<CongTyVanTaiDto>> LayDanhSachVanTaiAsync();
    Task<CongTyVanTaiDto> LuuVanTaiAsync(CongTyVanTaiDto duLieu);
    Task<bool> XoaVanTaiAsync(string maVanTai);

    // 5. Nhập hàng về kho (VND + Phí vận tải, không hải quan)
    Task<IReadOnlyList<PhieuNhapKhoDto>> LayDanhSachPhieuNhapAsync();
    Task<PhieuNhapKhoDto> TaoPhieuNhapKhoAsync(PhieuNhapKhoDto duLieu);
    Task<bool> XoaPhieuNhapKhoAsync(string maPhieuNhap);

    // 6. Hóa đơn Nhập / Xuất (VND + Phí vận tải)
    Task<IReadOnlyList<HoaDonMuaBanDto>> LayDanhSachHoaDonAsync();
    Task<HoaDonMuaBanDto> TaoHoaDonAsync(HoaDonMuaBanDto duLieu);
    Task<HoaDonMuaBanDto?> GhiNhanThanhToanHoaDonAsync(string soHoaDon, decimal soTien);

    void ResetData();
}
