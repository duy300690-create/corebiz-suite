using System.Net.Http.Json;

namespace CoreBiz.Erp.Web.Services;

public abstract class ErpApiServiceBase<TDto>(HttpClient httpClient, string endpoint)
{
    public async Task<IReadOnlyList<TDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<TDto>>(endpoint);
        return items ?? [];
    }

    public async Task<TDto?> CreateAsync(TDto dto)
    {
        var response = await httpClient.PostAsJsonAsync(endpoint, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TDto>();
    }
}
