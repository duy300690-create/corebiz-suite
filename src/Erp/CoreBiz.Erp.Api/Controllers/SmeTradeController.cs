using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/sme")]
public class SmeTradeController(ISmeTradeService dichVuThuongMai) : ControllerBase
{
    [HttpGet("units")]
    public async Task<ActionResult<IReadOnlyList<DonViTinhDto>>> LayDanhSachDonViTinhAsync(CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LayDanhSachDonViTinhAsync(cancellationToken));

    [HttpPost("units")]
    public async Task<ActionResult<DonViTinhDto>> LuuDonViTinhAsync([FromBody] DonViTinhDto duLieu, CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LuuDonViTinhAsync(duLieu, cancellationToken));

    [HttpDelete("units/{maDvt}")]
    public async Task<IActionResult> XoaDonViTinhAsync(string maDvt, CancellationToken cancellationToken)
        => await dichVuThuongMai.XoaDonViTinhAsync(maDvt, cancellationToken) ? NoContent() : BadRequest("Không thể xóa đơn vị tính cơ sở hoặc không tìm thấy.");

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<LoaiSanPhamDto>>> LayDanhSachLoaiSanPhamAsync(CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LayDanhSachLoaiSanPhamAsync(cancellationToken));

    [HttpPost("categories")]
    public async Task<ActionResult<LoaiSanPhamDto>> LuuLoaiSanPhamAsync([FromBody] LoaiSanPhamDto duLieu, CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LuuLoaiSanPhamAsync(duLieu, cancellationToken));

    [HttpDelete("categories/{maLoai}")]
    public async Task<IActionResult> XoaLoaiSanPhamAsync(string maLoai, CancellationToken cancellationToken)
        => await dichVuThuongMai.XoaLoaiSanPhamAsync(maLoai, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<NhaCungCapDto>>> LayDanhSachNhaCungCapAsync(CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LayDanhSachNhaCungCapAsync(cancellationToken));

    [HttpPost("suppliers")]
    public async Task<ActionResult<NhaCungCapDto>> LuuNhaCungCapAsync([FromBody] NhaCungCapDto duLieu, CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LuuNhaCungCapAsync(duLieu, cancellationToken));

    [HttpDelete("suppliers/{maNcc}")]
    public async Task<IActionResult> XoaNhaCungCapAsync(string maNcc, CancellationToken cancellationToken)
        => await dichVuThuongMai.XoaNhaCungCapAsync(maNcc, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("transports")]
    public async Task<ActionResult<IReadOnlyList<CongTyVanTaiDto>>> LayDanhSachVanTaiAsync(CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LayDanhSachVanTaiAsync(cancellationToken));

    [HttpPost("transports")]
    public async Task<ActionResult<CongTyVanTaiDto>> LuuVanTaiAsync([FromBody] CongTyVanTaiDto duLieu, CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LuuVanTaiAsync(duLieu, cancellationToken));

    [HttpDelete("transports/{maVanTai}")]
    public async Task<IActionResult> XoaVanTaiAsync(string maVanTai, CancellationToken cancellationToken)
        => await dichVuThuongMai.XoaVanTaiAsync(maVanTai, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("inbound")]
    public async Task<ActionResult<IReadOnlyList<PhieuNhapKhoDto>>> LayDanhSachPhieuNhapAsync(CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LayDanhSachPhieuNhapAsync(cancellationToken));

    [HttpPost("inbound")]
    public async Task<ActionResult<PhieuNhapKhoDto>> TaoPhieuNhapKhoAsync([FromBody] PhieuNhapKhoDto duLieu, CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.TaoPhieuNhapKhoAsync(duLieu, cancellationToken));

    [HttpDelete("inbound/{maPhieuNhap}")]
    public async Task<IActionResult> XoaPhieuNhapKhoAsync(string maPhieuNhap, CancellationToken cancellationToken)
        => await dichVuThuongMai.XoaPhieuNhapKhoAsync(maPhieuNhap, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("invoices")]
    public async Task<ActionResult<IReadOnlyList<HoaDonMuaBanDto>>> LayDanhSachHoaDonAsync(CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.LayDanhSachHoaDonAsync(cancellationToken));

    [HttpPost("invoices")]
    public async Task<ActionResult<HoaDonMuaBanDto>> TaoHoaDonAsync([FromBody] HoaDonMuaBanDto duLieu, CancellationToken cancellationToken)
        => Ok(await dichVuThuongMai.TaoHoaDonAsync(duLieu, cancellationToken));

    [HttpPost("invoices/{soHoaDon}/pay")]
    public async Task<ActionResult<HoaDonMuaBanDto>> GhiNhanThanhToanAsync(string soHoaDon, [FromQuery] decimal amount, CancellationToken cancellationToken)
        => await dichVuThuongMai.GhiNhanThanhToanHoaDonAsync(soHoaDon, amount, cancellationToken) is { } daCapNhat ? Ok(daCapNhat) : NotFound();
}
