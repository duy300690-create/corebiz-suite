using System.Net.Http.Json;

namespace CoreBiz.Erp.Web.Services;

/// <summary>
/// Lớp cơ sở dùng chung cho các API Service dạng CRUD trong cổng ERP, tránh lặp lại mã gọi HttpClient.
/// </summary>
public abstract class BaseCrudApiService<TDto>(HttpClient httpClient, string endpoint)
{
    protected HttpClient HttpClient => httpClient;
    protected string Endpoint => endpoint;

    public virtual async Task<List<TDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<TDto>>(endpoint);
        return items ?? [];
    }

    public virtual async Task<TDto?> CreateAsync(TDto dto)
    {
        var response = await httpClient.PostAsJsonAsync(endpoint, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TDto>();
    }

    public virtual async Task<TDto?> UpdateAsync(string code, TDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"{endpoint}/{Uri.EscapeDataString(code)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TDto>();
    }

    public virtual async Task DeleteAsync(string code)
    {
        var response = await httpClient.DeleteAsync($"{endpoint}/{Uri.EscapeDataString(code)}");
        response.EnsureSuccessStatusCode();
    }

    protected async Task<int> ImportItemsAsync(List<TDto> items)
    {
        var response = await httpClient.PostAsJsonAsync($"{endpoint}/import", items);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }
}

