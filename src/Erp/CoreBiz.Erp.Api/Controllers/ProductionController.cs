using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductionController(IProductionService productionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductionOrderDto>>> GetAll()
        => Ok(await productionService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<ProductionOrderDto>> Create([FromBody] ProductionOrderDto dto)
        => Ok(await productionService.CreateAsync(dto));

    [HttpPut("{orderCode}")]
    public async Task<ActionResult<ProductionOrderDto>> Update(string orderCode, [FromBody] ProductionOrderDto dto)
    {
        var updated = await productionService.UpdateAsync(orderCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{orderCode}")]
    public async Task<IActionResult> Delete(string orderCode)
        => await productionService.DeleteAsync(orderCode) ? NoContent() : NotFound();
}
