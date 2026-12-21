using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InvoiceDto>>> LayDanhSachHoaDonAsync([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null, CancellationToken cancellationToken = default)
        => Ok(await invoiceService.GetAllAsync(fromDate, toDate, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<InvoiceDto>> TaoHoaDonAsync([FromBody] InvoiceDto dto, CancellationToken cancellationToken)
        => Ok(await invoiceService.CreateAsync(dto, cancellationToken));

    [HttpPut("{invoiceCode}")]
    public async Task<ActionResult<InvoiceDto>> CapNhatHoaDonAsync(string invoiceCode, [FromBody] InvoiceDto dto, CancellationToken cancellationToken)
    {
        var updated = await invoiceService.UpdateAsync(invoiceCode, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{invoiceCode}")]
    public async Task<IActionResult> XoaHoaDonAsync(string invoiceCode, CancellationToken cancellationToken)
        => await invoiceService.DeleteAsync(invoiceCode, cancellationToken) ? NoContent() : NotFound();
}

