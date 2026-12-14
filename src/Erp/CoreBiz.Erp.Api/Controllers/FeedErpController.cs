using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/feed")]
public class FeedErpController(
    IFeedDistributionService feedService,
    ISmeTradeService smeTradeService,
    IAuditLogService auditLogService) : ControllerBase
{
    [HttpPost("reset-data")]
    public IActionResult ResetData()
    {
        feedService.ResetData();
        smeTradeService.ResetData();
        auditLogService.ResetData();
        return Ok(new { message = "Đã khôi phục toàn bộ dữ liệu mẫu ban đầu." });
    }
    [HttpGet("dashboard")]
    public async Task<ActionResult<FeedDashboardDto>> GetDashboardAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetDashboardAsync(cancellationToken));

    [HttpPost("period-lock/toggle")]
    public async Task<ActionResult<PeriodLockStatusDto>> TogglePeriodLockAsync([FromQuery] string actor = "Giám đốc", CancellationToken cancellationToken = default)
        => Ok(await feedService.TogglePeriodLockAsync(actor, cancellationToken));

    [HttpGet("skus")]
    public async Task<ActionResult<IReadOnlyList<FeedSkuDto>>> GetSkusAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetSkusAsync(cancellationToken));

    [HttpPost("skus")]
    public async Task<ActionResult<FeedSkuDto>> CreateSkuAsync([FromBody] FeedSkuDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateSkuAsync(dto, cancellationToken));

    [HttpPut("skus/{sku}")]
    public async Task<ActionResult<FeedSkuDto>> UpdateSkuAsync(string sku, [FromBody] FeedSkuDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateSkuAsync(sku, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("skus/{sku}")]
    public async Task<IActionResult> DeleteSkuAsync(string sku, CancellationToken cancellationToken)
        => await feedService.DeleteSkuAsync(sku, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<FeedCustomerDto>>> GetCustomersAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetCustomersAsync(cancellationToken));

    [HttpPost("customers")]
    public async Task<ActionResult<FeedCustomerDto>> CreateCustomerAsync([FromBody] FeedCustomerDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateCustomerAsync(dto, cancellationToken));

    [HttpPut("customers/{customerCode}")]
    public async Task<ActionResult<FeedCustomerDto>> UpdateCustomerAsync(string customerCode, [FromBody] FeedCustomerDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateCustomerAsync(customerCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("customers/{customerCode}")]
    public async Task<IActionResult> DeleteCustomerAsync(string customerCode, CancellationToken cancellationToken)
        => await feedService.DeleteCustomerAsync(customerCode, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("lots")]
    public async Task<ActionResult<IReadOnlyList<FeedWarehouseLotDto>>> GetLotsAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetWarehouseLotsAsync(cancellationToken));

    [HttpPost("lots")]
    public async Task<ActionResult<FeedWarehouseLotDto>> CreateLotAsync([FromBody] FeedWarehouseLotDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateLotAsync(dto, cancellationToken));

    [HttpPut("lots/{lotCode}")]
    public async Task<ActionResult<FeedWarehouseLotDto>> UpdateLotAsync(string lotCode, [FromBody] FeedWarehouseLotDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateLotAsync(lotCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("lots/{lotCode}")]
    public async Task<IActionResult> DeleteLotAsync(string lotCode, CancellationToken cancellationToken)
        => await feedService.DeleteLotAsync(lotCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("lots/repack")]
    public async Task<IActionResult> RepackDamagedAsync([FromBody] RepackDamagedRequest req, CancellationToken cancellationToken)
        => await feedService.RepackDamagedBagsAsync(req, cancellationToken) ? Ok() : BadRequest("Không đủ bao hoặc sai mã lô.");

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<FeedSalesOrderDto>>> GetOrdersAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetOrdersAsync(cancellationToken));

    [HttpPost("orders")]
    public async Task<ActionResult<FeedSalesOrderDto>> CreateOrderAsync([FromBody] FeedSalesOrderDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateOrderAsync(dto, cancellationToken));

    [HttpPut("orders/{orderCode}")]
    public async Task<ActionResult<FeedSalesOrderDto>> UpdateOrderAsync(string orderCode, [FromBody] FeedSalesOrderDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateOrderAsync(orderCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("orders/{orderCode}")]
    public async Task<IActionResult> DeleteOrderAsync(string orderCode, CancellationToken cancellationToken)
        => await feedService.DeleteOrderAsync(orderCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("orders/{orderCode}/approve")]
    public async Task<ActionResult<FeedSalesOrderDto>> ApproveOrderAsync(string orderCode, [FromQuery] bool approved = true, [FromQuery] string note = "", CancellationToken cancellationToken = default)
        => await feedService.ApproveOrderAsync(orderCode, approved, note, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpGet("cod")]
    public async Task<ActionResult<IReadOnlyList<CodCollectionDto>>> GetCodAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetCodCollectionsAsync(cancellationToken));

    [HttpPost("cod")]
    public async Task<ActionResult<CodCollectionDto>> CreateCodAsync([FromBody] CodCollectionDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateCodAsync(dto, cancellationToken));

    [HttpPut("cod/{codCode}")]
    public async Task<ActionResult<CodCollectionDto>> UpdateCodAsync(string codCode, [FromBody] CodCollectionDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateCodAsync(codCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("cod/{codCode}")]
    public async Task<IActionResult> DeleteCodAsync(string codCode, CancellationToken cancellationToken)
        => await feedService.DeleteCodAsync(codCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("cod/{codCode}/confirm")]
    public async Task<ActionResult<CodCollectionDto>> ConfirmCodAsync(string codCode, CancellationToken cancellationToken)
        => await feedService.ConfirmCodReceiptAsync(codCode, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpGet("dispatch")]
    public async Task<ActionResult<IReadOnlyList<DispatchTripDto>>> GetDispatchAsync(CancellationToken cancellationToken)
        => Ok(await feedService.GetDispatchTripsAsync(cancellationToken));

    [HttpPost("dispatch")]
    public async Task<ActionResult<DispatchTripDto>> CreateDispatchAsync([FromBody] DispatchTripDto dto, CancellationToken cancellationToken)
        => Ok(await feedService.CreateDispatchTripAsync(dto, cancellationToken));

    [HttpPut("dispatch/{tripCode}")]
    public async Task<ActionResult<DispatchTripDto>> UpdateDispatchAsync(string tripCode, [FromBody] DispatchTripDto dto, CancellationToken cancellationToken)
        => await feedService.UpdateDispatchTripAsync(tripCode, dto, cancellationToken) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("dispatch/{tripCode}")]
    public async Task<IActionResult> DeleteDispatchAsync(string tripCode, CancellationToken cancellationToken)
        => await feedService.DeleteDispatchTripAsync(tripCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("dispatch/{tripCode}/epod")]
    public async Task<ActionResult<DispatchTripDto>> ConfirmEpodAsync(string tripCode, CancellationToken cancellationToken)
        => await feedService.ConfirmEpodAsync(tripCode, cancellationToken) is { } updated ? Ok(updated) : NotFound();
}
