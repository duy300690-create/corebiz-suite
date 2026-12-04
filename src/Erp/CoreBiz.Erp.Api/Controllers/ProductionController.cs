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
}
