using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll()
        => Ok(await customerService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerDto dto)
        => Ok(await customerService.CreateAsync(dto));

    [HttpPut("{customerCode}")]
    public async Task<ActionResult<CustomerDto>> Update(string customerCode, [FromBody] CustomerDto dto)
    {
        var updated = await customerService.UpdateAsync(customerCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{customerCode}")]
    public async Task<IActionResult> Delete(string customerCode)
        => await customerService.DeleteAsync(customerCode) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> Import([FromBody] List<CustomerDto> items)
        => Ok(await customerService.ImportAsync(items));
}

