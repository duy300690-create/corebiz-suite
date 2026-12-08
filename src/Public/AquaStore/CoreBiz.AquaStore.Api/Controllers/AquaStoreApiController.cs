using CoreBiz.AquaStore.Api.Interfaces;
using CoreBiz.Shared.Contracts.AquaStore;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Api.Controllers;

[ApiController]
[Route("api/aquastore")]
public class AquaStoreApiController(IAquaStoreService storeService) : ControllerBase
{
    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<AquaProductDto>>> GetProducts()
        => Ok(await storeService.GetProductsAsync());

    [HttpGet("products/{id:int}")]
    public async Task<ActionResult<AquaProductDto>> GetProduct(int id)
        => await storeService.GetProductByIdAsync(id) is { } p ? Ok(p) : NotFound();

    [HttpGet("articles")]
    public async Task<ActionResult<IReadOnlyList<AquaArticleDto>>> GetArticles()
        => Ok(await storeService.GetArticlesAsync());

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<AquaOrderDto>>> SearchOrders([FromQuery] string? q = null)
        => Ok(await storeService.SearchOrdersAsync(q));

    [HttpPost("orders")]
    public async Task<ActionResult<AquaOrderDto>> CreateOrder([FromBody] AquaOrderDto order)
        => Ok(await storeService.CreateOrderAsync(order));

    [HttpPost("quotes")]
    public async Task<ActionResult<WholesaleQuoteRequestDto>> CreateQuote([FromBody] WholesaleQuoteRequestDto quote)
        => Ok(await storeService.CreateQuoteAsync(quote));

    [HttpGet("quotes")]
    public async Task<ActionResult<IReadOnlyList<WholesaleQuoteRequestDto>>> GetQuotes()
        => Ok(await storeService.GetQuotesAsync());
}

