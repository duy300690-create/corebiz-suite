using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmeInvoicesModel(SmeTradeApiService dichVuThuongMai, ILogger<SmeInvoicesModel> logger) : PageModel
{
    public List<HoaDonMuaBanDto> DsHoaDon { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            DsHoaDon = await dichVuThuongMai.LayDanhSachHoaDonAsync(HttpContext.RequestAborted);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách hóa đơn mua bán SME.");
        }
    }

    public async Task<IActionResult> OnPostThanhToanAsync(string soHoaDon, decimal soTien)
    {
        var hoaDonCapNhat = await dichVuThuongMai.GhiNhanThanhToanAsync(soHoaDon, soTien, HttpContext.RequestAborted);
        return hoaDonCapNhat is null ? NotFound() : new JsonResult(hoaDonCapNhat);
    }
}
