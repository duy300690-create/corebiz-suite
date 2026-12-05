using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class ProductApiService(HttpClient httpClient)
{
    public async Task<List<ProductDto>> GetAllAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<ProductDto>>("api/products");
        return items ?? [];
    }

    public async Task<ProductDto?> CreateAsync(ProductDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/products", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task<ProductDto?> UpdateAsync(string sku, ProductDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/products/{Uri.EscapeDataString(sku)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task DeleteAsync(string sku)
    {
        var response = await httpClient.DeleteAsync($"api/products/{Uri.EscapeDataString(sku)}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<int> ImportAsync(List<ProductDto> items)
    {
        var response = await httpClient.PostAsJsonAsync("api/products/import", items);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>();
    }
}

