using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> LayDanhSachSanPhamAsync(CancellationToken cancellationToken)
        => Ok(await productService.GetAllAsync(cancellationToken));

    [HttpGet("{sku}")]
    public async Task<ActionResult<ProductDto>> LaySanPhamTheoMaAsync(string sku, CancellationToken cancellationToken)
    {
        var item = await productService.GetBySkuAsync(sku, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> TaoSanPhamAsync([FromBody] ProductDto dto, CancellationToken cancellationToken)
        => Ok(await productService.CreateAsync(dto, cancellationToken));

    [HttpPut("{sku}")]
    public async Task<ActionResult<ProductDto>> CapNhatSanPhamAsync(string sku, [FromBody] ProductDto dto, CancellationToken cancellationToken)
    {
        var updated = await productService.UpdateAsync(sku, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{sku}")]
    public async Task<IActionResult> XoaSanPhamAsync(string sku, CancellationToken cancellationToken)
        => await productService.DeleteAsync(sku, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("import")]
    public async Task<ActionResult<int>> NhapDanhSachSanPhamAsync([FromBody] List<ProductDto> items, CancellationToken cancellationToken)
        => Ok(await productService.ImportAsync(items, cancellationToken));
}

