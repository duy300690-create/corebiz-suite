using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasingController(IPurchasingService purchasingService) : ControllerBase
{
    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<SupplierDto>>> GetSuppliers()
        => Ok(await purchasingService.GetSuppliersAsync());

    [HttpPost("suppliers")]
    public async Task<ActionResult<SupplierDto>> CreateSupplier([FromBody] SupplierDto dto)
        => Ok(await purchasingService.CreateSupplierAsync(dto));

    [HttpPut("suppliers/{supplierCode}")]
    public async Task<ActionResult<SupplierDto>> UpdateSupplier(string supplierCode, [FromBody] SupplierDto dto)
    {
        var updated = await purchasingService.UpdateSupplierAsync(supplierCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("suppliers/{supplierCode}")]
    public async Task<IActionResult> DeleteSupplier(string supplierCode)
        => await purchasingService.DeleteSupplierAsync(supplierCode) ? NoContent() : NotFound();

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderDto>>> GetOrders()
        => Ok(await purchasingService.GetOrdersAsync());

    [HttpPost("orders")]
    public async Task<ActionResult<PurchaseOrderDto>> CreateOrder([FromBody] PurchaseOrderDto dto)
        => Ok(await purchasingService.CreateOrderAsync(dto));

    [HttpPut("orders/{poCode}")]
    public async Task<ActionResult<PurchaseOrderDto>> UpdateOrder(string poCode, [FromBody] PurchaseOrderDto dto)
    {
        var updated = await purchasingService.UpdateOrderAsync(poCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("orders/{poCode}")]
    public async Task<IActionResult> DeleteOrder(string poCode)
        => await purchasingService.DeleteOrderAsync(poCode) ? NoContent() : NotFound();
}

