using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductionController(IProductionService productionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductionOrderDto>>> LayDanhSachLenhSanXuatAsync(CancellationToken cancellationToken)
        => Ok(await productionService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ProductionOrderDto>> TaoLenhSanXuatAsync([FromBody] ProductionOrderDto dto, CancellationToken cancellationToken)
        => Ok(await productionService.CreateAsync(dto, cancellationToken));

    [HttpPut("{orderCode}")]
    public async Task<ActionResult<ProductionOrderDto>> CapNhatLenhSanXuatAsync(string orderCode, [FromBody] ProductionOrderDto dto, CancellationToken cancellationToken)
    {
        var updated = await productionService.UpdateAsync(orderCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{orderCode}")]
    public async Task<IActionResult> XoaLenhSanXuatAsync(string orderCode, CancellationToken cancellationToken)
        => await productionService.DeleteAsync(orderCode, cancellationToken) ? NoContent() : NotFound();
}
