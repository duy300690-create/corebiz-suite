using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class SmeTradeApiService(HttpClient httpClient)
{
    public async Task<List<DonViTinhDto>> LayDanhSachDonViTinhAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<DonViTinhDto>>("api/sme/units", cancellationToken) ?? [];

    public async Task LuuDonViTinhAsync(DonViTinhDto duLieu, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/units", duLieu, cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaDonViTinhAsync(string maDvt, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/units/{Uri.EscapeDataString(maDvt)}", cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<LoaiSanPhamDto>> LayDanhSachLoaiSanPhamAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<LoaiSanPhamDto>>("api/sme/categories", cancellationToken) ?? [];

    public async Task LuuLoaiSanPhamAsync(LoaiSanPhamDto duLieu, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/categories", duLieu, cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaLoaiSanPhamAsync(string maLoai, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/categories/{Uri.EscapeDataString(maLoai)}", cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<NhaCungCapDto>> LayDanhSachNhaCungCapAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<NhaCungCapDto>>("api/sme/suppliers", cancellationToken) ?? [];

    public async Task LuuNhaCungCapAsync(NhaCungCapDto duLieu, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/suppliers", duLieu, cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaNhaCungCapAsync(string maNcc, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/suppliers/{Uri.EscapeDataString(maNcc)}", cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<CongTyVanTaiDto>> LayDanhSachVanTaiAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<CongTyVanTaiDto>>("api/sme/transports", cancellationToken) ?? [];

    public async Task LuuVanTaiAsync(CongTyVanTaiDto duLieu, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/transports", duLieu, cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task XoaVanTaiAsync(string maVanTai, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/transports/{Uri.EscapeDataString(maVanTai)}", cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<PhieuNhapKhoDto>> LayDanhSachPhieuNhapAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<PhieuNhapKhoDto>>("api/sme/inbound", cancellationToken) ?? [];

    public async Task<PhieuNhapKhoDto?> TaoPhieuNhapKhoAsync(PhieuNhapKhoDto duLieu, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.PostAsJsonAsync("api/sme/inbound", duLieu, cancellationToken);
        ketQua.EnsureSuccessStatusCode();
        return await ketQua.Content.ReadFromJsonAsync<PhieuNhapKhoDto>(cancellationToken);
    }

    public async Task XoaPhieuNhapKhoAsync(string maPhieuNhap, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.DeleteAsync($"api/sme/inbound/{Uri.EscapeDataString(maPhieuNhap)}", cancellationToken);
        ketQua.EnsureSuccessStatusCode();
    }

    public async Task<List<HoaDonMuaBanDto>> LayDanhSachHoaDonAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<HoaDonMuaBanDto>>("api/sme/invoices", cancellationToken) ?? [];

    public async Task<HoaDonMuaBanDto?> GhiNhanThanhToanAsync(string soHoaDon, decimal soTien, CancellationToken cancellationToken = default)
    {
        var ketQua = await httpClient.PostAsync($"api/sme/invoices/{Uri.EscapeDataString(soHoaDon)}/pay?amount={soTien}", null, cancellationToken);
        ketQua.EnsureSuccessStatusCode();
        return await ketQua.Content.ReadFromJsonAsync<HoaDonMuaBanDto>(cancellationToken);
    }
}
