using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HrController(IHrService hrService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetAllAsync(CancellationToken cancellationToken)
        => Ok(await hrService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> CreateAsync([FromBody] EmployeeDto dto, CancellationToken cancellationToken)
        => Ok(await hrService.CreateAsync(dto, cancellationToken));

    [HttpPut("{employeeCode}")]
    public async Task<ActionResult<EmployeeDto>> UpdateAsync(string employeeCode, [FromBody] EmployeeDto dto, CancellationToken cancellationToken)
    {
        var updated = await hrService.UpdateAsync(employeeCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{employeeCode}")]
    public async Task<IActionResult> DeleteAsync(string employeeCode, CancellationToken cancellationToken)
        => await hrService.DeleteAsync(employeeCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> ImportAsync([FromBody] List<EmployeeDto> items, CancellationToken cancellationToken)
        => Ok(await hrService.ImportAsync(items, cancellationToken));
}
