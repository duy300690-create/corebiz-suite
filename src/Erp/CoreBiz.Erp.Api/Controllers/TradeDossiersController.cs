using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradeDossiersController(ITradeDossierService dossierService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TradeDossierDto>>> LayDanhSachHoSoAsync(CancellationToken cancellationToken)
        => Ok(await dossierService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<TradeDossierDto>> TaoHoSoAsync([FromBody] TradeDossierDto dto, CancellationToken cancellationToken)
        => Ok(await dossierService.CreateAsync(dto, cancellationToken));

    [HttpPut("{dossierCode}")]
    public async Task<ActionResult<TradeDossierDto>> CapNhatHoSoAsync(string dossierCode, [FromBody] TradeDossierDto dto, CancellationToken cancellationToken)
    {
        var updated = await dossierService.UpdateAsync(dossierCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{dossierCode}")]
    public async Task<IActionResult> XoaHoSoAsync(string dossierCode, CancellationToken cancellationToken)
        => await dossierService.DeleteAsync(dossierCode, cancellationToken) ? NoContent() : NotFound();
}

