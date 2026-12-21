using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController(ISalesOrderService salesOrderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SalesOrderDto>>> LayDanhSachDonBanHangAsync(CancellationToken cancellationToken)
        => Ok(await salesOrderService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<SalesOrderDto>> TaoDonBanHangAsync([FromBody] SalesOrderDto dto, CancellationToken cancellationToken)
        => Ok(await salesOrderService.CreateAsync(dto, cancellationToken));

    [HttpPut("{orderCode}")]
    public async Task<ActionResult<SalesOrderDto>> CapNhatDonBanHangAsync(string orderCode, [FromBody] SalesOrderDto dto, CancellationToken cancellationToken)
    {
        var updated = await salesOrderService.UpdateAsync(orderCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{orderCode}")]
    public async Task<IActionResult> XoaDonBanHangAsync(string orderCode, CancellationToken cancellationToken)
        => await salesOrderService.DeleteAsync(orderCode, cancellationToken) ? NoContent() : NotFound();
}

