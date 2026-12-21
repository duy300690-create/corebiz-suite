using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HrController(IHrService hrService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> LayDanhSachNhanVienAsync(CancellationToken cancellationToken)
        => Ok(await hrService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> TaoNhanVienAsync([FromBody] EmployeeDto dto, CancellationToken cancellationToken)
        => Ok(await hrService.CreateAsync(dto, cancellationToken));

    [HttpPut("{employeeCode}")]
    public async Task<ActionResult<EmployeeDto>> CapNhatNhanVienAsync(string employeeCode, [FromBody] EmployeeDto dto, CancellationToken cancellationToken)
    {
        var updated = await hrService.UpdateAsync(employeeCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{employeeCode}")]
    public async Task<IActionResult> XoaNhanVienAsync(string employeeCode, CancellationToken cancellationToken)
        => await hrService.DeleteAsync(employeeCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> NhapDanhSachNhanVienAsync([FromBody] List<EmployeeDto> items, CancellationToken cancellationToken)
        => Ok(await hrService.ImportAsync(items, cancellationToken));
}
