using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountingController(IAccountingService accountingService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AccountingVoucherDto>>> GetAll()
        => Ok(await accountingService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<AccountingVoucherDto>> Create([FromBody] AccountingVoucherDto dto)
        => Ok(await accountingService.CreateAsync(dto));

    [HttpPut("{voucherCode}")]
    public async Task<ActionResult<AccountingVoucherDto>> Update(string voucherCode, [FromBody] AccountingVoucherDto dto)
    {
        var updated = await accountingService.UpdateAsync(voucherCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{voucherCode}")]
    public async Task<IActionResult> Delete(string voucherCode)
        => await accountingService.DeleteAsync(voucherCode) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> Import([FromBody] List<AccountingVoucherDto> items)
        => Ok(await accountingService.ImportAsync(items));
}
