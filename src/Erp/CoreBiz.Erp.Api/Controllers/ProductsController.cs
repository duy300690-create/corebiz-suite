using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll()
        => Ok(await productService.GetAllAsync());

    [HttpGet("{sku}")]
    public async Task<ActionResult<ProductDto>> GetBySku(string sku)
    {
        var item = await productService.GetBySkuAsync(sku);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductDto dto)
        => Ok(await productService.CreateAsync(dto));

    [HttpPut("{sku}")]
    public async Task<ActionResult<ProductDto>> Update(string sku, [FromBody] ProductDto dto)
    {
        var updated = await productService.UpdateAsync(sku, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{sku}")]
    public async Task<IActionResult> Delete(string sku)
        => await productService.DeleteAsync(sku) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> Import([FromBody] List<ProductDto> items)
        => Ok(await productService.ImportAsync(items));
}

