using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmeUnitsCategoriesModel(SmeTradeApiService dichVuThuongMai) : PageModel
{
    public List<DonViTinhDto> DsDonViTinh { get; set; } = [];
    public List<LoaiSanPhamDto> DsLoaiSanPham { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            DsDonViTinh = await dichVuThuongMai.LayDanhSachDonViTinhAsync();
            DsLoaiSanPham = await dichVuThuongMai.LayDanhSachLoaiSanPhamAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostLuuDonViTinhAsync([FromBody] DonViTinhDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.MaDvt) || string.IsNullOrWhiteSpace(duLieu.TenDvt))
            return BadRequest("Vui lòng nhập Mã ĐVT và Tên đơn vị tính.");
        await dichVuThuongMai.LuuDonViTinhAsync(duLieu);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaDonViTinhAsync(string maDvt)
    {
        await dichVuThuongMai.XoaDonViTinhAsync(maDvt);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostLuuLoaiSanPhamAsync([FromBody] LoaiSanPhamDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.MaLoai) || string.IsNullOrWhiteSpace(duLieu.TenLoai))
            return BadRequest("Vui lòng nhập Mã loại và Tên loại sản phẩm.");
        await dichVuThuongMai.LuuLoaiSanPhamAsync(duLieu);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostXoaLoaiSanPhamAsync(string maLoai)
    {
        await dichVuThuongMai.XoaLoaiSanPhamAsync(maLoai);
        return new OkResult();
    }
}
