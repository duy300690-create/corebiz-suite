using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasingController(IPurchasingService purchasingService) : ControllerBase
{
    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<SupplierDto>>> LayDanhSachNhaCungCapAsync(CancellationToken cancellationToken)
        => Ok(await purchasingService.GetSuppliersAsync(cancellationToken));

    [HttpPost("suppliers")]
    public async Task<ActionResult<SupplierDto>> TaoNhaCungCapAsync([FromBody] SupplierDto dto, CancellationToken cancellationToken)
        => Ok(await purchasingService.CreateSupplierAsync(dto, cancellationToken));

    [HttpPut("suppliers/{supplierCode}")]
    public async Task<ActionResult<SupplierDto>> CapNhatNhaCungCapAsync(string supplierCode, [FromBody] SupplierDto dto, CancellationToken cancellationToken)
    {
        var updated = await purchasingService.UpdateSupplierAsync(supplierCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("suppliers/{supplierCode}")]
    public async Task<IActionResult> XoaNhaCungCapAsync(string supplierCode, CancellationToken cancellationToken)
        => await purchasingService.DeleteSupplierAsync(supplierCode, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderDto>>> LayDanhSachDonMuaHangAsync(CancellationToken cancellationToken)
        => Ok(await purchasingService.GetOrdersAsync(cancellationToken));

    [HttpPost("orders")]
    public async Task<ActionResult<PurchaseOrderDto>> TaoDonMuaHangAsync([FromBody] PurchaseOrderDto dto, CancellationToken cancellationToken)
        => Ok(await purchasingService.CreateOrderAsync(dto, cancellationToken));

    [HttpPut("orders/{poCode}")]
    public async Task<ActionResult<PurchaseOrderDto>> CapNhatDonMuaHangAsync(string poCode, [FromBody] PurchaseOrderDto dto, CancellationToken cancellationToken)
    {
        var updated = await purchasingService.UpdateOrderAsync(poCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("orders/{poCode}")]
    public async Task<IActionResult> XoaDonMuaHangAsync(string poCode, CancellationToken cancellationToken)
        => await purchasingService.DeleteOrderAsync(poCode, cancellationToken) ? NoContent() : NotFound();
}

