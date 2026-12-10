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
    public async Task<ActionResult<FeedDashboardDto>> GetDashboard()
        => Ok(await feedService.GetDashboardAsync());

    [HttpPost("period-lock/toggle")]
    public async Task<ActionResult<PeriodLockStatusDto>> TogglePeriodLock([FromQuery] string actor = "Giám đốc")
        => Ok(await feedService.TogglePeriodLockAsync(actor));

    [HttpGet("skus")]
    public async Task<ActionResult<IReadOnlyList<FeedSkuDto>>> GetSkus()
        => Ok(await feedService.GetSkusAsync());

    [HttpPost("skus")]
    public async Task<ActionResult<FeedSkuDto>> CreateSku([FromBody] FeedSkuDto dto)
        => Ok(await feedService.CreateSkuAsync(dto));

    [HttpPut("skus/{sku}")]
    public async Task<ActionResult<FeedSkuDto>> UpdateSku(string sku, [FromBody] FeedSkuDto dto)
        => await feedService.UpdateSkuAsync(sku, dto) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("skus/{sku}")]
    public async Task<IActionResult> DeleteSku(string sku)
        => await feedService.DeleteSkuAsync(sku) ? NoContent() : NotFound();

    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<FeedCustomerDto>>> GetCustomers()
        => Ok(await feedService.GetCustomersAsync());

    [HttpPost("customers")]
    public async Task<ActionResult<FeedCustomerDto>> CreateCustomer([FromBody] FeedCustomerDto dto)
        => Ok(await feedService.CreateCustomerAsync(dto));

    [HttpPut("customers/{customerCode}")]
    public async Task<ActionResult<FeedCustomerDto>> UpdateCustomer(string customerCode, [FromBody] FeedCustomerDto dto)
        => await feedService.UpdateCustomerAsync(customerCode, dto) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("customers/{customerCode}")]
    public async Task<IActionResult> DeleteCustomer(string customerCode)
        => await feedService.DeleteCustomerAsync(customerCode) ? NoContent() : NotFound();

    [HttpGet("lots")]
    public async Task<ActionResult<IReadOnlyList<FeedWarehouseLotDto>>> GetLots()
        => Ok(await feedService.GetWarehouseLotsAsync());

    [HttpPost("lots")]
    public async Task<ActionResult<FeedWarehouseLotDto>> CreateLot([FromBody] FeedWarehouseLotDto dto)
        => Ok(await feedService.CreateLotAsync(dto));

    [HttpPut("lots/{lotCode}")]
    public async Task<ActionResult<FeedWarehouseLotDto>> UpdateLot(string lotCode, [FromBody] FeedWarehouseLotDto dto)
        => await feedService.UpdateLotAsync(lotCode, dto) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("lots/{lotCode}")]
    public async Task<IActionResult> DeleteLot(string lotCode)
        => await feedService.DeleteLotAsync(lotCode) ? NoContent() : NotFound();

    [HttpPost("lots/repack")]
    public async Task<IActionResult> RepackDamaged([FromBody] RepackDamagedRequest req)
        => await feedService.RepackDamagedBagsAsync(req) ? Ok() : BadRequest("Không đủ bao hoặc sai mã lô.");

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<FeedSalesOrderDto>>> GetOrders()
        => Ok(await feedService.GetOrdersAsync());

    [HttpPost("orders")]
    public async Task<ActionResult<FeedSalesOrderDto>> CreateOrder([FromBody] FeedSalesOrderDto dto)
        => Ok(await feedService.CreateOrderAsync(dto));

    [HttpPut("orders/{orderCode}")]
    public async Task<ActionResult<FeedSalesOrderDto>> UpdateOrder(string orderCode, [FromBody] FeedSalesOrderDto dto)
        => await feedService.UpdateOrderAsync(orderCode, dto) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("orders/{orderCode}")]
    public async Task<IActionResult> DeleteOrder(string orderCode)
        => await feedService.DeleteOrderAsync(orderCode) ? NoContent() : NotFound();

    [HttpPost("orders/{orderCode}/approve")]
    public async Task<ActionResult<FeedSalesOrderDto>> ApproveOrder(string orderCode, [FromQuery] bool approved = true, [FromQuery] string note = "")
        => await feedService.ApproveOrderAsync(orderCode, approved, note) is { } updated ? Ok(updated) : NotFound();

    [HttpGet("cod")]
    public async Task<ActionResult<IReadOnlyList<CodCollectionDto>>> GetCod()
        => Ok(await feedService.GetCodCollectionsAsync());

    [HttpPost("cod")]
    public async Task<ActionResult<CodCollectionDto>> CreateCod([FromBody] CodCollectionDto dto)
        => Ok(await feedService.CreateCodAsync(dto));

    [HttpPut("cod/{codCode}")]
    public async Task<ActionResult<CodCollectionDto>> UpdateCod(string codCode, [FromBody] CodCollectionDto dto)
        => await feedService.UpdateCodAsync(codCode, dto) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("cod/{codCode}")]
    public async Task<IActionResult> DeleteCod(string codCode)
        => await feedService.DeleteCodAsync(codCode) ? NoContent() : NotFound();

    [HttpPost("cod/{codCode}/confirm")]
    public async Task<ActionResult<CodCollectionDto>> ConfirmCod(string codCode)
        => await feedService.ConfirmCodReceiptAsync(codCode) is { } updated ? Ok(updated) : NotFound();

    [HttpGet("dispatch")]
    public async Task<ActionResult<IReadOnlyList<DispatchTripDto>>> GetDispatch()
        => Ok(await feedService.GetDispatchTripsAsync());

    [HttpPost("dispatch")]
    public async Task<ActionResult<DispatchTripDto>> CreateDispatch([FromBody] DispatchTripDto dto)
        => Ok(await feedService.CreateDispatchTripAsync(dto));

    [HttpPut("dispatch/{tripCode}")]
    public async Task<ActionResult<DispatchTripDto>> UpdateDispatch(string tripCode, [FromBody] DispatchTripDto dto)
        => await feedService.UpdateDispatchTripAsync(tripCode, dto) is { } updated ? Ok(updated) : NotFound();

    [HttpDelete("dispatch/{tripCode}")]
    public async Task<IActionResult> DeleteDispatch(string tripCode)
        => await feedService.DeleteDispatchTripAsync(tripCode) ? NoContent() : NotFound();

    [HttpPost("dispatch/{tripCode}/epod")]
    public async Task<ActionResult<DispatchTripDto>> ConfirmEpod(string tripCode)
        => await feedService.ConfirmEpodAsync(tripCode) is { } updated ? Ok(updated) : NotFound();
}
