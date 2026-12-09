using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/sme")]
public class SmeTradeController(ISmeTradeService dichVuThuongMai) : ControllerBase
{
    [HttpGet("units")]
    public async Task<ActionResult<IReadOnlyList<DonViTinhDto>>> LayDanhSachDonViTinh()
        => Ok(await dichVuThuongMai.LayDanhSachDonViTinhAsync());

    [HttpPost("units")]
    public async Task<ActionResult<DonViTinhDto>> LuuDonViTinh([FromBody] DonViTinhDto duLieu)
        => Ok(await dichVuThuongMai.LuuDonViTinhAsync(duLieu));

    [HttpDelete("units/{maDvt}")]
    public async Task<IActionResult> XoaDonViTinh(string maDvt)
        => await dichVuThuongMai.XoaDonViTinhAsync(maDvt) ? NoContent() : BadRequest("Không thể xóa đơn vị tính cơ sở hoặc không tìm thấy.");

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<LoaiSanPhamDto>>> LayDanhSachLoaiSanPham()
        => Ok(await dichVuThuongMai.LayDanhSachLoaiSanPhamAsync());

    [HttpPost("categories")]
    public async Task<ActionResult<LoaiSanPhamDto>> LuuLoaiSanPham([FromBody] LoaiSanPhamDto duLieu)
        => Ok(await dichVuThuongMai.LuuLoaiSanPhamAsync(duLieu));

    [HttpDelete("categories/{maLoai}")]
    public async Task<IActionResult> XoaLoaiSanPham(string maLoai)
        => await dichVuThuongMai.XoaLoaiSanPhamAsync(maLoai) ? NoContent() : NotFound();

    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<NhaCungCapDto>>> LayDanhSachNhaCungCap()
        => Ok(await dichVuThuongMai.LayDanhSachNhaCungCapAsync());

    [HttpPost("suppliers")]
    public async Task<ActionResult<NhaCungCapDto>> LuuNhaCungCap([FromBody] NhaCungCapDto duLieu)
        => Ok(await dichVuThuongMai.LuuNhaCungCapAsync(duLieu));

    [HttpDelete("suppliers/{maNcc}")]
    public async Task<IActionResult> XoaNhaCungCap(string maNcc)
        => await dichVuThuongMai.XoaNhaCungCapAsync(maNcc) ? NoContent() : NotFound();

    [HttpGet("transports")]
    public async Task<ActionResult<IReadOnlyList<CongTyVanTaiDto>>> LayDanhSachVanTai()
        => Ok(await dichVuThuongMai.LayDanhSachVanTaiAsync());

    [HttpPost("transports")]
    public async Task<ActionResult<CongTyVanTaiDto>> LuuVanTai([FromBody] CongTyVanTaiDto duLieu)
        => Ok(await dichVuThuongMai.LuuVanTaiAsync(duLieu));

    [HttpDelete("transports/{maVanTai}")]
    public async Task<IActionResult> XoaVanTai(string maVanTai)
        => await dichVuThuongMai.XoaVanTaiAsync(maVanTai) ? NoContent() : NotFound();

    [HttpGet("inbound")]
    public async Task<ActionResult<IReadOnlyList<PhieuNhapKhoDto>>> LayDanhSachPhieuNhap()
        => Ok(await dichVuThuongMai.LayDanhSachPhieuNhapAsync());

    [HttpPost("inbound")]
    public async Task<ActionResult<PhieuNhapKhoDto>> TaoPhieuNhapKho([FromBody] PhieuNhapKhoDto duLieu)
        => Ok(await dichVuThuongMai.TaoPhieuNhapKhoAsync(duLieu));

    [HttpDelete("inbound/{maPhieuNhap}")]
    public async Task<IActionResult> XoaPhieuNhapKho(string maPhieuNhap)
        => await dichVuThuongMai.XoaPhieuNhapKhoAsync(maPhieuNhap) ? NoContent() : NotFound();

    [HttpGet("invoices")]
    public async Task<ActionResult<IReadOnlyList<HoaDonMuaBanDto>>> LayDanhSachHoaDon()
        => Ok(await dichVuThuongMai.LayDanhSachHoaDonAsync());

    [HttpPost("invoices")]
    public async Task<ActionResult<HoaDonMuaBanDto>> TaoHoaDon([FromBody] HoaDonMuaBanDto duLieu)
        => Ok(await dichVuThuongMai.TaoHoaDonAsync(duLieu));

    [HttpPost("invoices/{soHoaDon}/pay")]
    public async Task<ActionResult<HoaDonMuaBanDto>> GhiNhanThanhToan(string soHoaDon, [FromQuery] decimal amount)
        => await dichVuThuongMai.GhiNhanThanhToanHoaDonAsync(soHoaDon, amount) is { } daCapNhat ? Ok(daCapNhat) : NotFound();
}
