using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface ITradeDossierService
{
    Task<IReadOnlyList<TradeDossierDto>> GetAllAsync();
    Task<TradeDossierDto> CreateAsync(TradeDossierDto dto);
    Task<TradeDossierDto?> UpdateAsync(string dossierCode, TradeDossierDto dto);
    Task<bool> DeleteAsync(string dossierCode);
}

