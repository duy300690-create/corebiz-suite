using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmeInboundModel(SmeTradeApiService dichVuThuongMai, FeedErpApiService dichVuPhanPhoi) : PageModel
{
    public List<PhieuNhapKhoDto> DsPhieuNhap { get; set; } = [];
    public List<NhaCungCapDto> DsNhaCungCap { get; set; } = [];
    public List<CongTyVanTaiDto> DsVanTai { get; set; } = [];
    public List<DonViTinhDto> DsDonViTinh { get; set; } = [];
    public List<FeedSkuDto> DsSanPham { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            DsPhieuNhap = await dichVuThuongMai.LayDanhSachPhieuNhapAsync();
            DsNhaCungCap = await dichVuThuongMai.LayDanhSachNhaCungCapAsync();
            DsVanTai = await dichVuThuongMai.LayDanhSachVanTaiAsync();
            DsDonViTinh = await dichVuThuongMai.LayDanhSachDonViTinhAsync();
            DsSanPham = await dichVuPhanPhoi.GetSkusAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostTaoPhieuNhapAsync([FromBody] PhieuNhapKhoDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.MaNcc) || duLieu.DanhSachHang.Count == 0)
            return BadRequest("Vui lòng chọn Nhà cung cấp và ít nhất 1 sản phẩm nhập kho.");

        var phieuMoi = await dichVuThuongMai.TaoPhieuNhapKhoAsync(duLieu);
        return new JsonResult(phieuMoi);
    }

    public async Task<IActionResult> OnPostXoaPhieuNhapAsync(string maPhieu)
    {
        await dichVuThuongMai.XoaPhieuNhapKhoAsync(maPhieu);
        return new OkResult();
    }
}
