using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class SmeInboundModel(
    SmeTradeApiService dichVuThuongMai,
    FeedErpApiService dichVuPhanPhoi,
    ILogger<SmeInboundModel> logger) : PageModel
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
            var ct = HttpContext.RequestAborted;
            DsPhieuNhap = await dichVuThuongMai.LayDanhSachPhieuNhapAsync(ct);
            DsNhaCungCap = await dichVuThuongMai.LayDanhSachNhaCungCapAsync(ct);
            DsVanTai = await dichVuThuongMai.LayDanhSachVanTaiAsync(ct);
            DsDonViTinh = await dichVuThuongMai.LayDanhSachDonViTinhAsync(ct);
            DsSanPham = await dichVuPhanPhoi.GetSkusAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải dữ liệu nhập kho SME.");
        }
    }

    public async Task<IActionResult> OnPostTaoPhieuNhapAsync([FromBody] PhieuNhapKhoDto duLieu)
    {
        if (string.IsNullOrWhiteSpace(duLieu.MaNcc) || duLieu.DanhSachHang.Count == 0)
            return BadRequest("Vui lòng chọn Nhà cung cấp và ít nhất 1 sản phẩm nhập kho.");

        var phieuMoi = await dichVuThuongMai.TaoPhieuNhapKhoAsync(duLieu, HttpContext.RequestAborted);
        return new JsonResult(phieuMoi);
    }

    public async Task<IActionResult> OnPostXoaPhieuNhapAsync(string maPhieu)
    {
        var kq = await dichVuThuongMai.XoaPhieuNhapKhoAsync(maPhieu, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }
}
