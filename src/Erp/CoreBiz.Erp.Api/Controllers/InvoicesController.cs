using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InvoiceDto>>> GetAll([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        => Ok(await invoiceService.GetAllAsync(fromDate, toDate));

    [HttpPost]
    public async Task<ActionResult<InvoiceDto>> Create([FromBody] InvoiceDto dto)
        => Ok(await invoiceService.CreateAsync(dto));

    [HttpPut("{invoiceCode}")]
    public async Task<ActionResult<InvoiceDto>> Update(string invoiceCode, [FromBody] InvoiceDto dto)
    {
        var updated = await invoiceService.UpdateAsync(invoiceCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{invoiceCode}")]
    public async Task<IActionResult> Delete(string invoiceCode)
        => await invoiceService.DeleteAsync(invoiceCode) ? NoContent() : NotFound();
}

