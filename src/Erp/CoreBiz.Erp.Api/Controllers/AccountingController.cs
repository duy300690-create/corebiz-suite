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
}
