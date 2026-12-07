using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet("stocks")]
    public async Task<ActionResult<IReadOnlyList<WarehouseStockDto>>> GetStocks()
        => Ok(await inventoryService.GetStocksAsync());

    [HttpGet("transactions")]
    public async Task<ActionResult<IReadOnlyList<StockTransactionDto>>> GetTransactions()
        => Ok(await inventoryService.GetTransactionsAsync());

    [HttpPost("transactions")]
    public async Task<ActionResult<StockTransactionDto>> CreateTransaction([FromBody] StockTransactionDto dto)
        => Ok(await inventoryService.CreateTransactionAsync(dto));

    [HttpPut("transactions/{transactionCode}")]
    public async Task<ActionResult<StockTransactionDto>> UpdateTransaction(string transactionCode, [FromBody] StockTransactionDto dto)
    {
        var updated = await inventoryService.UpdateTransactionAsync(transactionCode, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("transactions/{transactionCode}")]
    public async Task<IActionResult> DeleteTransaction(string transactionCode)
        => await inventoryService.DeleteTransactionAsync(transactionCode) ? NoContent() : NotFound();
}

