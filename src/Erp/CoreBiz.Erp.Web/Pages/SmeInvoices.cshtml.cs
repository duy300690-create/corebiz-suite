using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmeInvoicesModel(SmeTradeApiService dichVuThuongMai) : PageModel
{
    public List<HoaDonMuaBanDto> DsHoaDon { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            DsHoaDon = await dichVuThuongMai.LayDanhSachHoaDonAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostThanhToanAsync(string soHoaDon, decimal soTien)
    {
        var hoaDonCapNhat = await dichVuThuongMai.GhiNhanThanhToanAsync(soHoaDon, soTien);
        return hoaDonCapNhat is null ? NotFound() : new JsonResult(hoaDonCapNhat);
    }
}
