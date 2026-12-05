using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController(IPayrollService payrollService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PayrollEntryDto>>> GetAll()
        => Ok(await payrollService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<PayrollEntryDto>> Create([FromBody] PayrollEntryDto dto)
        => Ok(await payrollService.CreateAsync(dto));

    [HttpPut("{payrollCode}")]
    public async Task<ActionResult<PayrollEntryDto>> Update(string payrollCode, [FromBody] PayrollEntryDto dto)
    {
        var updated = await payrollService.UpdateAsync(payrollCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{payrollCode}")]
    public async Task<IActionResult> Delete(string payrollCode)
        => await payrollService.DeleteAsync(payrollCode) ? NoContent() : NotFound();
}
