using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HrController(IHrService hrService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetAll()
        => Ok(await hrService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeDto dto)
        => Ok(await hrService.CreateAsync(dto));

    [HttpPut("{employeeCode}")]
    public async Task<ActionResult<EmployeeDto>> Update(string employeeCode, [FromBody] EmployeeDto dto)
    {
        var updated = await hrService.UpdateAsync(employeeCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{employeeCode}")]
    public async Task<IActionResult> Delete(string employeeCode)
        => await hrService.DeleteAsync(employeeCode) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> Import([FromBody] List<EmployeeDto> items)
        => Ok(await hrService.ImportAsync(items));
}
