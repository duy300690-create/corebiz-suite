using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class SmeTradeApiService(HttpClient httpClient)
{
    public async Task<List<DonViTinhDto>> LayDanhSachDonViTinhAsync()
        => await httpClient.GetFromJsonAsync<List<DonViTinhDto>>("api/sme/units") ?? [];

    public async Task LuuDonViTinhAsync(DonViTinhDto duLieu)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/units", duLieu);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaDonViTinhAsync(string maDvt)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/units/{Uri.EscapeDataString(maDvt)}");
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<LoaiSanPhamDto>> LayDanhSachLoaiSanPhamAsync()
        => await httpClient.GetFromJsonAsync<List<LoaiSanPhamDto>>("api/sme/categories") ?? [];

    public async Task LuuLoaiSanPhamAsync(LoaiSanPhamDto duLieu)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/categories", duLieu);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaLoaiSanPhamAsync(string maLoai)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/categories/{Uri.EscapeDataString(maLoai)}");
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<NhaCungCapDto>> LayDanhSachNhaCungCapAsync()
        => await httpClient.GetFromJsonAsync<List<NhaCungCapDto>>("api/sme/suppliers") ?? [];

    public async Task LuuNhaCungCapAsync(NhaCungCapDto duLieu)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/suppliers", duLieu);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaNhaCungCapAsync(string maNcc)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/suppliers/{Uri.EscapeDataString(maNcc)}");
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<CongTyVanTaiDto>> LayDanhSachVanTaiAsync()
        => await httpClient.GetFromJsonAsync<List<CongTyVanTaiDto>>("api/sme/transports") ?? [];

    public async Task LuuVanTaiAsync(CongTyVanTaiDto duLieu)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/transports", duLieu);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaVanTaiAsync(string maVanTai)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/transports/{Uri.EscapeDataString(maVanTai)}");
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<PhieuNhapKhoDto>> LayDanhSachPhieuNhapAsync()
        => await httpClient.GetFromJsonAsync<List<PhieuNhapKhoDto>>("api/sme/inbound") ?? [];

    public async Task<PhieuNhapKhoDto?> TaoPhieuNhapKhoAsync(PhieuNhapKhoDto duLieu)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/inbound", duLieu);
        ketQua.EnsureSuccessStatusCode();
        return await ketQua.Content.ReadFromJsonAsync<PhieuNhapKhoDto>();
    }

    public async Task XoaPhieuNhapKhoAsync(string maPhieuNhap)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/inbound/{Uri.EscapeDataString(maPhieuNhap)}");
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<HoaDonMuaBanDto>> LayDanhSachHoaDonAsync()
        => await httpClient.GetFromJsonAsync<List<HoaDonMuaBanDto>>("api/sme/invoices") ?? [];

    public async Task<HoaDonMuaBanDto?> GhiNhanThanhToanAsync(string soHoaDon, decimal soTien)
    {
        var ketQua = await httpClient.PostAsync($"api/sme/invoices/{Uri.EscapeDataString(soHoaDon)}/pay?amount={soTien}", null);
        ketQua.EnsureSuccessStatusCode();
        return await ketQua.Content.ReadFromJsonAsync<HoaDonMuaBanDto>();
    }
}
