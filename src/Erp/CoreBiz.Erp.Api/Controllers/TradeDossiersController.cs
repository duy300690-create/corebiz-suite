using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradeDossiersController(ITradeDossierService dossierService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TradeDossierDto>>> GetAll()
        => Ok(await dossierService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<TradeDossierDto>> Create([FromBody] TradeDossierDto dto)
        => Ok(await dossierService.CreateAsync(dto));

    [HttpPut("{dossierCode}")]
    public async Task<ActionResult<TradeDossierDto>> Update(string dossierCode, [FromBody] TradeDossierDto dto)
    {
        var updated = await dossierService.UpdateAsync(dossierCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{dossierCode}")]
    public async Task<IActionResult> Delete(string dossierCode)
        => await dossierService.DeleteAsync(dossierCode) ? NoContent() : NotFound();
}

