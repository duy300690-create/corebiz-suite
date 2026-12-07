using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController(ISalesOrderService salesOrderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SalesOrderDto>>> GetAll()
        => Ok(await salesOrderService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<SalesOrderDto>> Create([FromBody] SalesOrderDto dto)
        => Ok(await salesOrderService.CreateAsync(dto));

    [HttpPut("{orderCode}")]
    public async Task<ActionResult<SalesOrderDto>> Update(string orderCode, [FromBody] SalesOrderDto dto)
    {
        var updated = await salesOrderService.UpdateAsync(orderCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{orderCode}")]
    public async Task<IActionResult> Delete(string orderCode)
        => await salesOrderService.DeleteAsync(orderCode) ? NoContent() : NotFound();
}

