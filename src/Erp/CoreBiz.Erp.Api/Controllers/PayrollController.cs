using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController(IPayrollService payrollService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PayrollEntryDto>>> GetAll()
        => Ok(await payrollService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<PayrollEntryDto>> Create([FromBody] PayrollEntryDto dto)
        => Ok(await payrollService.CreateAsync(dto));
}
