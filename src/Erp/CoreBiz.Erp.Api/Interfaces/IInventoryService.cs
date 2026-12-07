using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IInventoryService
{
    Task<IReadOnlyList<WarehouseStockDto>> GetStocksAsync();
    Task<IReadOnlyList<StockTransactionDto>> GetTransactionsAsync();
    Task<StockTransactionDto> CreateTransactionAsync(StockTransactionDto dto);
    Task<StockTransactionDto?> UpdateTransactionAsync(string transactionCode, StockTransactionDto dto);
    Task<bool> DeleteTransactionAsync(string transactionCode);
}

