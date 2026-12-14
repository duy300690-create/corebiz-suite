using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAllAsync(CancellationToken cancellationToken)
        => Ok(await customerService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateAsync([FromBody] CustomerDto dto, CancellationToken cancellationToken)
        => Ok(await customerService.CreateAsync(dto, cancellationToken));

    [HttpPut("{customerCode}")]
    public async Task<ActionResult<CustomerDto>> UpdateAsync(string customerCode, [FromBody] CustomerDto dto, CancellationToken cancellationToken)
    {
        var updated = await customerService.UpdateAsync(customerCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{customerCode}")]
    public async Task<IActionResult> DeleteAsync(string customerCode, CancellationToken cancellationToken)
        => await customerService.DeleteAsync(customerCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> ImportAsync([FromBody] List<CustomerDto> items, CancellationToken cancellationToken)
        => Ok(await customerService.ImportAsync(items, cancellationToken));
}

