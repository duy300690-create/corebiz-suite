using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmeUnitsCategoriesModel(
    SmeTradeApiService dichVuThuongMai,
    ILogger<SmeUnitsCategoriesModel> logger) : PageModel
{
    public List<DonViTinhDto> DsDonViTinh { get; set; } = [];
    public List<LoaiSanPhamDto> DsLoaiSanPham { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            var ct = HttpContext.RequestAborted;
            DsDonViTinh = await dichVuThuongMai.LayDanhSachDonViTinhAsync(ct);
            DsLoaiSanPham = await dichVuThuongMai.LayDanhSachLoaiSanPhamAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh mục ĐVT và loại sản phẩm.");
        }
    }

    public async Task<IActionResult> OnPostLuuDonViTinhAsync([FromBody] DonViTinhDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.MaDvt) || string.IsNullOrWhiteSpace(duLieu.TenDvt))
            return BadRequest("Vui lòng nhập Mã ĐVT và Tên đơn vị tính.");
        await dichVuThuongMai.LuuDonViTinhAsync(duLieu, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaDonViTinhAsync(string maDvt)
    {
        var kq = await dichVuThuongMai.XoaDonViTinhAsync(maDvt, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public async Task<IActionResult> OnPostLuuLoaiSanPhamAsync([FromBody] LoaiSanPhamDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.MaLoai) || string.IsNullOrWhiteSpace(duLieu.TenLoai))
            return BadRequest("Vui lòng nhập Mã loại và Tên loại sản phẩm.");
        await dichVuThuongMai.LuuLoaiSanPhamAsync(duLieu, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaLoaiSanPhamAsync(string maLoai)
    {
        var kq = await dichVuThuongMai.XoaLoaiSanPhamAsync(maLoai, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }
}
