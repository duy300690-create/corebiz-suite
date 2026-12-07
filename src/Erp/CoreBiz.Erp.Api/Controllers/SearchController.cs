using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController(IGlobalSearchService globalSearchService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GlobalCodeSearchResultDto>>> Search([FromQuery] string code)
        => Ok(await globalSearchService.SearchByCodeAsync(code));
}

