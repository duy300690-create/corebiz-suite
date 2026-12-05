using System.Net.Http.Json;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class AccessControlApiService(HttpClient httpClient)
{
    public async Task<List<UserAccountDto>> GetUsersAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<UserAccountDto>>("api/accesscontrol/users");
        return items ?? [];
    }

    public async Task<UserAccountDto?> CreateUserAsync(UserAccountDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/accesscontrol/users", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserAccountDto>();
    }

    public async Task<UserAccountDto?> UpdateUserAsync(string userId, UserAccountDto dto)
    {
        var response = await httpClient.PutAsJsonAsync($"api/accesscontrol/users/{Uri.EscapeDataString(userId)}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserAccountDto>();
    }

    public async Task DeleteUserAsync(string userId)
    {
        var response = await httpClient.DeleteAsync($"api/accesscontrol/users/{Uri.EscapeDataString(userId)}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<UserAccountDto?> ToggleUserActiveAsync(string userId)
    {
        var response = await httpClient.PostAsync($"api/accesscontrol/users/{Uri.EscapeDataString(userId)}/toggle", null);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserAccountDto>();
    }

    public async Task<List<RolePermissionDto>> GetRolesAsync()
    {
        var items = await httpClient.GetFromJsonAsync<List<RolePermissionDto>>("api/accesscontrol/roles");
        return items ?? [];
    }

    public async Task<RolePermissionDto?> UpdateRoleAsync(RolePermissionDto dto)
    {
        var response = await httpClient.PutAsJsonAsync("api/accesscontrol/roles", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RolePermissionDto>();
    }
}

