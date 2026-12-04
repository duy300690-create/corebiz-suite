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
}
