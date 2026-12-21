using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class ThungRacModel(
    TienIchHeThongApiService dichVuTienIch,
    ILogger<ThungRacModel> logger) : PageModel
{
    public List<BanGhiDaXoaDto> DanhSachDaXoa { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            DanhSachDaXoa = await dichVuTienIch.LayDanhSachThungRacAsync(HttpContext.RequestAborted);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách thùng rác.");
        }
    }

    public async Task<IActionResult> OnPostKhoiPhucAsync(string loaiBang, string maBanGhi)
    {
        var kq = await dichVuTienIch.KhoiPhucBanGhiAsync(loaiBang, maBanGhi, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }
}

