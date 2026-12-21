using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class NhatKyHeThongModel(
    TienIchHeThongApiService dichVuTienIch,
    ILogger<NhatKyHeThongModel> logger) : PageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? TuNgay { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? DenNgay { get; set; }
    [BindProperty(SupportsGet = true)] public string? PhanHe { get; set; }
    [BindProperty(SupportsGet = true)] public string? TuKhoa { get; set; }
    [BindProperty(SupportsGet = true)] public int Trang { get; set; } = 1;

    public KetQuaNhatKyPhanTrangDto KetQua { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            KetQua = await dichVuTienIch.LayNhatKyPhanTrangAsync(
                TuNgay, DenNgay, PhanHe, TuKhoa, Trang, 25, HttpContext.RequestAborted);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải nhật ký thao tác hệ thống.");
        }
    }
}

