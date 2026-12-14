using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController(IPayrollService payrollService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PayrollEntryDto>>> GetAllAsync(CancellationToken cancellationToken)
        => Ok(await payrollService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<PayrollEntryDto>> CreateAsync([FromBody] PayrollEntryDto dto, CancellationToken cancellationToken)
        => Ok(await payrollService.CreateAsync(dto, cancellationToken));

    [HttpPut("{payrollCode}")]
    public async Task<ActionResult<PayrollEntryDto>> UpdateAsync(string payrollCode, [FromBody] PayrollEntryDto dto, CancellationToken cancellationToken)
    {
        var updated = await payrollService.UpdateAsync(payrollCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{payrollCode}")]
    public async Task<IActionResult> DeleteAsync(string payrollCode, CancellationToken cancellationToken)
        => await payrollService.DeleteAsync(payrollCode, cancellationToken) ? NoContent() : NotFound();
}
