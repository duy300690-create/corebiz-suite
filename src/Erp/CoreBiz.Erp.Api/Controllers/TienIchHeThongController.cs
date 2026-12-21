using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/tien-ich")]
public class TienIchHeThongController(ITienIchHeThongService dichVuTienIch) : ControllerBase
{
    [HttpGet("nhat-ky")]
    public async Task<ActionResult<KetQuaNhatKyPhanTrangDto>> LayNhatKyPhanTrangAsync(
        [FromQuery] DateOnly? tuNgay,
        [FromQuery] DateOnly? denNgay,
        [FromQuery] string? phanHe,
        [FromQuery] string? tuKhoa,
        [FromQuery] int trang = 1,
        [FromQuery] int kichThuocTrang = 20,
        CancellationToken cancellationToken = default)
        => Ok(await dichVuTienIch.LayNhatKyPhanTrangAsync(tuNgay, denNgay, phanHe, tuKhoa, trang, kichThuocTrang, cancellationToken));

    [HttpGet("canh-bao")]
    public async Task<ActionResult<IReadOnlyList<CanhBaoHeThongDto>>> LayDanhSachCanhBaoAsync(CancellationToken cancellationToken = default)
        => Ok(await dichVuTienIch.LayDanhSachCanhBaoAsync(cancellationToken));

    [HttpGet("thung-rac")]
    public async Task<ActionResult<IReadOnlyList<BanGhiDaXoaDto>>> LayDanhSachThungRacAsync(CancellationToken cancellationToken = default)
        => Ok(await dichVuTienIch.LayDanhSachThungRacAsync(cancellationToken));

    [HttpPost("thung-rac/khoi-phuc")]
    public async Task<IActionResult> KhoiPhucBanGhiAsync(
        [FromQuery] string loaiBang,
        [FromQuery] string maBanGhi,
        CancellationToken cancellationToken = default)
    {
        var kq = await dichVuTienIch.KhoiPhucBanGhiAsync(loaiBang, maBanGhi, cancellationToken);
        return kq.ThanhCong ? Ok(new { message = kq.ThongBao }) : BadRequest(new { message = kq.ThongBao });
    }

    [HttpGet("lich-su-phien-ban")]
    public async Task<ActionResult<IReadOnlyList<PhienBanLichSuDto>>> LayLichSuPhienBanAsync(
        [FromQuery] string loaiBang,
        [FromQuery] string maBanGhi,
        CancellationToken cancellationToken = default)
        => Ok(await dichVuTienIch.LayLichSuPhienBanAsync(loaiBang, maBanGhi, cancellationToken));
}

