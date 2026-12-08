using CoreBiz.Shared.Contracts.AquaStore;

namespace CoreBiz.AquaStore.Api.Interfaces;

public interface IAquaStoreService
{
    Task<IReadOnlyList<AquaProductDto>> GetProductsAsync();
    Task<AquaProductDto?> GetProductByIdAsync(int id);
    Task<IReadOnlyList<AquaArticleDto>> GetArticlesAsync();
    Task<AquaOrderDto> CreateOrderAsync(AquaOrderDto order);
    Task<IReadOnlyList<AquaOrderDto>> SearchOrdersAsync(string? keyword);
    Task<WholesaleQuoteRequestDto> CreateQuoteAsync(WholesaleQuoteRequestDto quote);
    Task<IReadOnlyList<WholesaleQuoteRequestDto>> GetQuotesAsync();
}

