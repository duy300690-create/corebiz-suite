using System.Net.Http.Json;

namespace CoreBiz.Erp.Web.Services;

/// <summary>
/// Lớp cơ sở dùng chung cho các API Service dạng CRUD trong cổng ERP, tránh lặp lại mã gọi HttpClient.
/// </summary>
public abstract class BaseCrudApiService<TDto>(HttpClient httpClient, string endpoint)
{
    protected HttpClient HttpClient => httpClient;
    protected string Endpoint => endpoint;

    public virtual async Task<List<TDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await httpClient.GetFromJsonAsync<List<TDto>>(endpoint, cancellationToken);
        return items ?? [];
    }

    public virtual async Task<TDto?> CreateAsync(TDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(endpoint, dto, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TDto>(cancellationToken);
    }

    public virtual async Task<TDto?> UpdateAsync(string code, TDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync($"{endpoint}/{Uri.EscapeDataString(code)}", dto, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TDto>(cancellationToken);
    }

    public virtual async Task DeleteAsync(string code, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"{endpoint}/{Uri.EscapeDataString(code)}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    protected async Task<int> ImportItemsAsync(List<TDto> items, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync($"{endpoint}/import", items, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>(cancellationToken);
    }
}

