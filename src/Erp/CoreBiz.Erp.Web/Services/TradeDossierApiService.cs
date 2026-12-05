using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class TradeDossierApiService(HttpClient httpClient)
{
    public async Task<List<TradeDossierDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<TradeDossierDto>>("api/tradedossiers");
        return items ?? [];
    }

    public async Task<TradeDossierDto?> CreateAsync(TradeDossierDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/tradedossiers", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TradeDossierDto>();
    }

    public async Task<TradeDossierDto?> UpdateAsync(string dossierCode, TradeDossierDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/tradedossiers/{Uri.EscapeDataString(dossierCode)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TradeDossierDto>();
    }

    public async Task DeleteAsync(string dossierCode)
    {
        var response = await httpClient.DeleteAsync($"api/tradedossiers/{Uri.EscapeDataString(dossierCode)}");
        response.EnsureSuccessStatusCode();
    }
}

