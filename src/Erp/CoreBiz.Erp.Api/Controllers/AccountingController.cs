using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountingController(IAccountingService accountingService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AccountingVoucherDto>>> LayDanhSachChungTuAsync(CancellationToken cancellationToken)
        => Ok(await accountingService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AccountingVoucherDto>> TaoChungTuAsync([FromBody] AccountingVoucherDto dto, CancellationToken cancellationToken)
        => Ok(await accountingService.CreateAsync(dto, cancellationToken));

    [HttpPut("{voucherCode}")]
    public async Task<ActionResult<AccountingVoucherDto>> CapNhatChungTuAsync(string voucherCode, [FromBody] AccountingVoucherDto dto, CancellationToken cancellationToken)
    {
        var updated = await accountingService.UpdateAsync(voucherCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{voucherCode}")]
    public async Task<IActionResult> XoaChungTuAsync(string voucherCode, CancellationToken cancellationToken)
        => await accountingService.DeleteAsync(voucherCode, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> NhapDanhSachChungTuAsync([FromBody] List<AccountingVoucherDto> items, CancellationToken cancellationToken)
        => Ok(await accountingService.ImportAsync(items, cancellationToken));
}
