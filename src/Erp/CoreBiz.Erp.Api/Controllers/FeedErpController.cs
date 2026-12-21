using CoreBiz.Erp.Api.Data;
using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/feed")]
public class FeedErpController(
    IFeedDistributionService feedService,
    IErpDataSeeder dataSeeder) : ControllerBase
{
    [HttpPost("reset-data")]
    public async Task<IActionResult> KhoiPhucDuLieuMauAsync(CancellationToken cancellationToken)
    {
        await dataSeeder.ResetAndSeedAsync(cancellationToken);
        return Ok(new { message = "Đã làm sạch database và khôi phục toàn bộ dữ liệu mẫu từ code thành công." });
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<FeedDashboardDto>> LayTongQuanAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetDashboardAsync(cancellationToken));

    [HttpPost("period-lock/toggle")]
    public async Task<ActionResult<PeriodLockStatusDto>> ChuyenTrangThaiKhoaKyAsync([FromQuery] string actor = "Giám đốc", CancellationToken cancellationToken = default)
        => Ok(await feedService.TogglePeriodLockAsync(actor, cancellationToken));

    [HttpGet("skus")]
    public async Task<ActionResult<IReadOnlyList<FeedSkuDto>>> LayDanhSachSanPhamAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetSkusAsync(cancellationToken));

    [HttpPost("skus")]
    public async Task<ActionResult<FeedSkuDto>> TaoSanPhamAsync([FromBody] FeedSkuDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateSkuAsync(dto, cancellationToken));

    [HttpPut("skus/{sku}")]
    public async Task<ActionResult<FeedSkuDto>> CapNhatSanPhamAsync(string sku, [FromBody] FeedSkuDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateSkuAsync(sku, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("skus/{sku}")]
    public async Task<IActionResult> XoaSanPhamAsync(string sku, CancellationToken cancellationToken)
    {
        var kq = await feedService.DeleteSkuAsync(sku, cancellationToken);
        return kq.ThanhCong ? NoContent() : BadRequest(new { message = kq.ThongBao });
    }

    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<FeedCustomerDto>>> LayDanhSachKhachHangAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetCustomersAsync(cancellationToken));

    [HttpPost("customers")]
    public async Task<ActionResult<FeedCustomerDto>> TaoKhachHangAsync([FromBody] FeedCustomerDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateCustomerAsync(dto, cancellationToken));

    [HttpPut("customers/{customerCode}")]
    public async Task<ActionResult<FeedCustomerDto>> CapNhatKhachHangAsync(string customerCode, [FromBody] FeedCustomerDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateCustomerAsync(customerCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("customers/{customerCode}")]
    public async Task<IActionResult> XoaKhachHangAsync(string customerCode, CancellationToken cancellationToken)
    {
        var kq = await feedService.DeleteCustomerAsync(customerCode, cancellationToken);
        return kq.ThanhCong ? NoContent() : BadRequest(new { message = kq.ThongBao });
    }

    [HttpGet("lots")]
    public async Task<ActionResult<IReadOnlyList<FeedWarehouseLotDto>>> LayDanhSachLoTonKhoAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetWarehouseLotsAsync(cancellationToken));

    [HttpPost("lots")]
    public async Task<ActionResult<FeedWarehouseLotDto>> TaoLoTonKhoAsync([FromBody] FeedWarehouseLotDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateLotAsync(dto, cancellationToken));

    [HttpPut("lots/{lotCode}")]
    public async Task<ActionResult<FeedWarehouseLotDto>> CapNhatLoTonKhoAsync(string lotCode, [FromBody] FeedWarehouseLotDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateLotAsync(lotCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("lots/{lotCode}")]
    public async Task<IActionResult> XoaLoTonKhoAsync(string lotCode, CancellationToken cancellationToken)
    {
        var kq = await feedService.DeleteLotAsync(lotCode, cancellationToken);
        return kq.ThanhCong ? NoContent() : BadRequest(new { message = kq.ThongBao });
    }

    [HttpPost("lots/repack")]
    public async Task<IActionResult> DonBaoRachAsync([FromBody] RepackDamagedRequest req, CancellationToken cancellationToken)
        => await feedService.RepackDamagedBagsAsync(req, cancellationToken) ? Ok() : BadRequest("Không đủ bao hoặc sai mã lô.");

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<FeedSalesOrderDto>>> LayDanhSachDonBanHangAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetOrdersAsync(cancellationToken));

    [HttpPost("orders")]
    public async Task<ActionResult<FeedSalesOrderDto>> TaoDonBanHangAsync([FromBody] FeedSalesOrderDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateOrderAsync(dto, cancellationToken));

    [HttpPut("orders/{orderCode}")]
    public async Task<ActionResult<FeedSalesOrderDto>> CapNhatDonBanHangAsync(string orderCode, [FromBody] FeedSalesOrderDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateOrderAsync(orderCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("orders/{orderCode}")]
    public async Task<IActionResult> XoaDonBanHangAsync(string orderCode, CancellationToken cancellationToken)
    {
        var kq = await feedService.DeleteOrderAsync(orderCode, cancellationToken);
        return kq.ThanhCong ? NoContent() : BadRequest(new { message = kq.ThongBao });
    }

    [HttpPost("orders/{orderCode}/approve")]
    public async Task<ActionResult<FeedSalesOrderDto>> DuyetDonBanHangAsync(string orderCode, [FromQuery] bool approved = true, [FromQuery] string note = "", CancellationToken cancellationToken = default)
        => await feedService.ApproveOrderAsync(orderCode, approved, note, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpGet("cod")]
    public async Task<ActionResult<IReadOnlyList<CodCollectionDto>>> LayDanhSachThuHoCodAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetCodCollectionsAsync(cancellationToken));

    [HttpPost("cod")]
    public async Task<ActionResult<CodCollectionDto>> TaoPhieuThuHoCodAsync([FromBody] CodCollectionDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateCodAsync(dto, cancellationToken));

    [HttpPut("cod/{codCode}")]
    public async Task<ActionResult<CodCollectionDto>> CapNhatPhieuThuHoCodAsync(string codCode, [FromBody] CodCollectionDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateCodAsync(codCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("cod/{codCode}")]
    public async Task<IActionResult> XoaPhieuThuHoCodAsync(string codCode, CancellationToken cancellationToken)
    {
        var kq = await feedService.DeleteCodAsync(codCode, cancellationToken);
        return kq.ThanhCong ? NoContent() : BadRequest(new { message = kq.ThongBao });
    }

    [HttpPost("cod/{codCode}/confirm")]
    public async Task<ActionResult<CodCollectionDto>> XacNhanNopQuyCodAsync(string codCode, CancellationToken cancellationToken)
        => await feedService.ConfirmCodReceiptAsync(codCode, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpGet("dispatch")]
    public async Task<ActionResult<IReadOnlyList<DispatchTripDto>>> LayDanhSachChuyenXeAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetDispatchTripsAsync(cancellationToken));

    [HttpPost("dispatch")]
    public async Task<ActionResult<DispatchTripDto>> TaoChuyenXeAsync([FromBody] DispatchTripDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateDispatchTripAsync(dto, cancellationToken));

    [HttpPut("dispatch/{tripCode}")]
    public async Task<ActionResult<DispatchTripDto>> CapNhatChuyenXeAsync(string tripCode, [FromBody] DispatchTripDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateDispatchTripAsync(tripCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("dispatch/{tripCode}")]
    public async Task<IActionResult> XoaChuyenXeAsync(string tripCode, CancellationToken cancellationToken)
    {
        var kq = await feedService.DeleteDispatchTripAsync(tripCode, cancellationToken);
        return kq.ThanhCong ? NoContent() : BadRequest(new { message = kq.ThongBao });
    }

    [HttpPost("dispatch/{tripCode}/epod")]
    public async Task<ActionResult<DispatchTripDto>> XacNhanGiaoHangEpodAsync(string tripCode, CancellationToken cancellationToken)
        => await feedService.ConfirmEpodAsync(tripCode, cancellationToken) is { } updated ? Ok(updated) : NotFound();
}
