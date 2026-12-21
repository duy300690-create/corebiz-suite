using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class IndexModel(
    FeedErpApiService feedApi,
    GlobalSearchApiService globalSearchService,
    TienIchHeThongApiService dichVuTienIch,
    ILogger<IndexModel> logger) : PageModel
{
    public FeedDashboardDto Dash { get; set; } = new();
    public bool ApiDisconnected { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Dash = await feedApi.GetDashboardAsync(HttpContext.RequestAborted);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể kết nối ERP API để tải Dashboard.");
            ApiDisconnected = true;
        }
    }

    public async Task<IActionResult> OnGetGlobalSearchAsync(string? code = "", string? nhom = "")
    {
        try
        {
            var results = await globalSearchService.SearchByCodeAsync(code, nhom, HttpContext.RequestAborted);
            return new JsonResult(results);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Lỗi tìm kiếm toàn hệ thống với mã {Code}.", code);
            return new JsonResult(Array.Empty<GlobalCodeSearchResultDto>());
        }
    }

    public async Task<IActionResult> OnGetDanhSachCanhBaoAsync()
    {
        try
        {
            var ds = await dichVuTienIch.LayDanhSachCanhBaoAsync(HttpContext.RequestAborted);
            return new JsonResult(ds);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách cảnh báo hệ thống.");
            return new JsonResult(Array.Empty<CanhBaoHeThongDto>());
        }
    }

    public async Task<IActionResult> OnGetLichSuPhienBanAsync(string loaiBang, string maBanGhi)
    {
        try
        {
            var ds = await dichVuTienIch.LayLichSuPhienBanAsync(loaiBang, maBanGhi, HttpContext.RequestAborted);
            return new JsonResult(ds);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải lịch sử phiên bản {LoaiBang} - {MaBanGhi}.", loaiBang, maBanGhi);
            return new JsonResult(Array.Empty<PhienBanLichSuDto>());
        }
    }

    public async Task<IActionResult> OnPostResetDataAsync()
    {
        await feedApi.ResetDataAsync(HttpContext.RequestAborted);
        return new JsonResult(new { success = true });
    }
}
