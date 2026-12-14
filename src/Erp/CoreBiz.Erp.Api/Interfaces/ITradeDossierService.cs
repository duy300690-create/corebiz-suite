using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ITradeDossierService
{
    Task<IReadOnlyList<TradeDossierDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TradeDossierDto> CreateAsync(TradeDossierDto dto, CancellationToken cancellationToken = default);
    Task<TradeDossierDto?> UpdateAsync(string dossierCode, TradeDossierDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string dossierCode, CancellationToken cancellationToken = default);
    Task<int> DeleteByPartnerAsync(string partnerCode, string partnerName, CancellationToken cancellationToken = default);
    Task<int> RemoveItemsBySkuAsync(string sku, CancellationToken cancellationToken = default);
}

