using CoreBiz.Shared.Contracts.AquaStore;

namespace CoreBiz.AquaStore.Api.Interfaces;

public interface IAquaStoreService
{
    Task<IReadOnlyList<AquaProductDto>> GetProductsAsync(CancellationToken cancellationToken = default);
    Task<AquaProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AquaArticleDto>> GetArticlesAsync(CancellationToken cancellationToken = default);
    Task<AquaOrderDto> CreateOrderAsync(AquaOrderDto order, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AquaOrderDto>> SearchOrdersAsync(string? keyword, CancellationToken cancellationToken = default);
    Task<WholesaleQuoteRequestDto> CreateQuoteAsync(WholesaleQuoteRequestDto quote, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WholesaleQuoteRequestDto>> GetQuotesAsync(CancellationToken cancellationToken = default);
}

