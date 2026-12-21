using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController(IGlobalSearchService globalSearchService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GlobalCodeSearchResultDto>>> TimKiemTheoMaAsync(
        [FromQuery] string? code = "",
        [FromQuery] string? nhom = "",
        CancellationToken cancellationToken = default)
        => Ok(await globalSearchService.SearchByCodeAsync(code, nhom, cancellationToken));
}

