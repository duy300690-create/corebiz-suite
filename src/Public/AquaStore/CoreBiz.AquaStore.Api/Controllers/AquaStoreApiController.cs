using CoreBiz.AquaStore.Api.Interfaces;
using CoreBiz.Shared.Contracts.AquaStore;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Api.Controllers;

[ApiController]
[Route("api/aquastore")]
public class AquaStoreApiController(IAquaStoreService storeService) : ControllerBase
{
    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<AquaProductDto>>> GetProductsAsync(CancellationToken cancellationToken)
        => Ok(await storeService.GetProductsAsync(cancellationToken));

    [HttpGet("products/{id:int}")]
    public async Task<ActionResult<AquaProductDto>> GetProductAsync(int id, CancellationToken cancellationToken)
        => await storeService.GetProductByIdAsync(id, cancellationToken) is { } p ? Ok(p) : NotFound();

    [HttpGet("articles")]
    public async Task<ActionResult<IReadOnlyList<AquaArticleDto>>> GetArticlesAsync(CancellationToken cancellationToken)
        => Ok(await storeService.GetArticlesAsync(cancellationToken));

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<AquaOrderDto>>> SearchOrdersAsync([FromQuery] string? q = null, CancellationToken cancellationToken = default)
        => Ok(await storeService.SearchOrdersAsync(q, cancellationToken));

    [HttpPost("orders")]
    public async Task<ActionResult<AquaOrderDto>> CreateOrderAsync([FromBody] AquaOrderDto order, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await storeService.CreateOrderAsync(order, cancellationToken));
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Dữ liệu đơn hàng không hợp lệ");
        }
    }

    [HttpPost("quotes")]
    public async Task<ActionResult<WholesaleQuoteRequestDto>> CreateQuoteAsync([FromBody] WholesaleQuoteRequestDto quote, CancellationToken cancellationToken)
        => Ok(await storeService.CreateQuoteAsync(quote, cancellationToken));

    [HttpGet("quotes")]
    public async Task<ActionResult<IReadOnlyList<WholesaleQuoteRequestDto>>> GetQuotesAsync(CancellationToken cancellationToken)
        => Ok(await storeService.GetQuotesAsync(cancellationToken));
}

