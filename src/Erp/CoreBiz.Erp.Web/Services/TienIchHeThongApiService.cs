using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class TienIchHeThongApiService(HttpClient httpClient)
{
    public async Task<KetQuaNhatKyPhanTrangDto> LayNhatKyPhanTrangAsync(
        DateOnly? tuNgay,
        DateOnly? denNgay,
        string? phanHe,
        string? tuKhoa,
        int trang = 1,
        int kichThuocTrang = 20,
        CancellationToken cancellationToken = default)
    {
        var qs = new List<string> { $"trang={trang}", $"kichThuocTrang={kichThuocTrang}" };
        if (tuNgay.HasValue) qs.Add($"tuNgay={tuNgay.Value:yyyy-MM-dd}");
        if (denNgay.HasValue) qs.Add($"denNgay={denNgay.Value:yyyy-MM-dd}");
        if (!string.IsNullOrWhiteSpace(phanHe)) qs.Add($"phanHe={Uri.EscapeDataString(phanHe.Trim())}");
        if (!string.IsNullOrWhiteSpace(tuKhoa)) qs.Add($"tuKhoa={Uri.EscapeDataString(tuKhoa.Trim())}");

        var url = "api/tien-ich/nhat-ky?" + string.Join("&", qs);
        return await httpClient.GetFromJsonAsync<KetQuaNhatKyPhanTrangDto>(url, cancellationToken) ?? new();
    }

    public async Task<List<CanhBaoHeThongDto>> LayDanhSachCanhBaoAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<CanhBaoHeThongDto>>("api/tien-ich/canh-bao", cancellationToken) ?? [];

    public async Task<List<BanGhiDaXoaDto>> LayDanhSachThungRacAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<List<BanGhiDaXoaDto>>("api/tien-ich/thung-rac", cancellationToken) ?? [];

    public async Task<KetQuaThaoTac> KhoiPhucBanGhiAsync(string loaiBang, string maBanGhi, CancellationToken cancellationToken = default)
    {
        var url = $"api/tien-ich/thung-rac/khoi-phuc?loaiBang={Uri.EscapeDataString(loaiBang)}&maBanGhi={Uri.EscapeDataString(maBanGhi)}";
        var res = await httpClient.PostAsync(url, null, cancellationToken);
        return await ApiResponseHelper.ReadResultAsync(res, cancellationToken);
    }

    public async Task<List<PhienBanLichSuDto>> LayLichSuPhienBanAsync(string loaiBang, string maBanGhi, CancellationToken cancellationToken = default)
    {
        var url = $"api/tien-ich/lich-su-phien-ban?loaiBang={Uri.EscapeDataString(loaiBang)}&maBanGhi={Uri.EscapeDataString(maBanGhi)}";
        return await httpClient.GetFromJsonAsync<List<PhienBanLichSuDto>>(url, cancellationToken) ?? [];
    }
}

