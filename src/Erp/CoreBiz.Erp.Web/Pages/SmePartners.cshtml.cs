using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmePartnersModel(SmeTradeApiService dichVuThuongMai, FeedErpApiService dichVuPhanPhoi) : PageModel
{
    public List<NhaCungCapDto> DsNhaCungCap { get; set; } = [];
    public List<FeedCustomerDto> DsKhachHang { get; set; } = [];
    public List<CongTyVanTaiDto> DsVanTai { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            DsNhaCungCap = await dichVuThuongMai.LayDanhSachNhaCungCapAsync();
            DsKhachHang = await dichVuPhanPhoi.GetCustomersAsync();
            DsVanTai = await dichVuThuongMai.LayDanhSachVanTaiAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostLuuNhaCungCapAsync([FromBody] NhaCungCapDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.TenCongTy)) return BadRequest("Vui lòng nhập tên nhà cung cấp.");
        await dichVuThuongMai.LuuNhaCungCapAsync(duLieu);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaNhaCungCapAsync(string maNcc)
    {
        await dichVuThuongMai.XoaNhaCungCapAsync(maNcc);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostLuuKhachHangAsync([FromBody] YeuCauLuuKhachHang yeuCau)
    {
        if (string.IsNullOrWhiteSpace(yeuCau.DuLieu.Name)) return BadRequest("Vui lòng nhập tên khách hàng.");
        if (yeuCau.LaCapNhat) await dichVuPhanPhoi.UpdateCustomerAsync(yeuCau.DuLieu.CustomerCode, yeuCau.DuLieu);
        else await dichVuPhanPhoi.CreateCustomerAsync(yeuCau.DuLieu);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaKhachHangAsync(string maKh)
    {
        await dichVuPhanPhoi.DeleteCustomerAsync(maKh);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostLuuVanTaiAsync([FromBody] CongTyVanTaiDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.TenCongTy)) return BadRequest("Vui lòng nhập tên công ty vận tải.");
        await dichVuThuongMai.LuuVanTaiAsync(duLieu);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaVanTaiAsync(string maVanTai)
    {
        await dichVuThuongMai.XoaVanTaiAsync(maVanTai);
        return new OkResult();
    }

    public class YeuCauLuuKhachHang { public bool LaCapNhat { get; set; } public FeedCustomerDto DuLieu { get; set; } = new(); }
}
