using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmePartnersModel(
    SmeTradeApiService dichVuThuongMai,
    FeedErpApiService dichVuPhanPhoi,
    ILogger<SmePartnersModel> logger) : PageModel
{
    public List<NhaCungCapDto> DsNhaCungCap { get; set; } = [];
    public List<FeedCustomerDto> DsKhachHang { get; set; } = [];
    public List<CongTyVanTaiDto> DsVanTai { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            var ct = HttpContext.RequestAborted;
            DsNhaCungCap = await dichVuThuongMai.LayDanhSachNhaCungCapAsync(ct);
            DsKhachHang = await dichVuPhanPhoi.GetCustomersAsync(ct);
            DsVanTai = await dichVuThuongMai.LayDanhSachVanTaiAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách đối tác SME.");
        }
    }

    public async Task<IActionResult> OnPostLuuNhaCungCapAsync([FromBody] NhaCungCapDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.TenCongTy)) return BadRequest("Vui lòng nhập tên nhà cung cấp.");
        await dichVuThuongMai.LuuNhaCungCapAsync(duLieu, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaNhaCungCapAsync(string maNcc)
    {
        var kq = await dichVuThuongMai.XoaNhaCungCapAsync(maNcc, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public async Task<IActionResult> OnPostLuuKhachHangAsync([FromBody] YeuCauLuuKhachHang yeuCau)
    {
        if (string.IsNullOrWhiteSpace(yeuCau.DuLieu.Name)) return BadRequest("Vui lòng nhập tên khách hàng.");
        if (yeuCau.LaCapNhat) await dichVuPhanPhoi.UpdateCustomerAsync(yeuCau.DuLieu.CustomerCode, yeuCau.DuLieu, HttpContext.RequestAborted);
        else await dichVuPhanPhoi.CreateCustomerAsync(yeuCau.DuLieu, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaKhachHangAsync(string maKh)
    {
        var kq = await dichVuPhanPhoi.DeleteCustomerAsync(maKh, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public async Task<IActionResult> OnPostLuuVanTaiAsync([FromBody] CongTyVanTaiDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.TenCongTy)) return BadRequest("Vui lòng nhập tên công ty vận tải.");
        await dichVuThuongMai.LuuVanTaiAsync(duLieu, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaVanTaiAsync(string maVanTai)
    {
        var kq = await dichVuThuongMai.XoaVanTaiAsync(maVanTai, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public class YeuCauLuuKhachHang { public bool LaCapNhat { get; set; } public FeedCustomerDto DuLieu { get; set; } = new(); }
}
