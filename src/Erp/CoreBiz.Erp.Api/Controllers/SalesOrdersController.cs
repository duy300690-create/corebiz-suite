using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController(ISalesOrderService salesOrderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SalesOrderDto>>> GetAllAsync(CancellationToken cancellationToken)
        => Ok(await salesOrderService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<SalesOrderDto>> CreateAsync([FromBody] SalesOrderDto dto, CancellationToken cancellationToken)
        => Ok(await salesOrderService.CreateAsync(dto, cancellationToken));

    [HttpPut("{orderCode}")]
    public async Task<ActionResult<SalesOrderDto>> UpdateAsync(string orderCode, [FromBody] SalesOrderDto dto, CancellationToken cancellationToken)
    {
        var updated = await salesOrderService.UpdateAsync(orderCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{orderCode}")]
    public async Task<IActionResult> DeleteAsync(string orderCode, CancellationToken cancellationToken)
        => await salesOrderService.DeleteAsync(orderCode, cancellationToken) ? NoContent() : NotFound();
}

