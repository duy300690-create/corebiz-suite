using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IUserAccessService
{
    Task<IReadOnlyList<UserAccountDto>> GetUsersAsync();
    Task<UserAccountDto> CreateUserAsync(UserAccountDto dto);
    Task<UserAccountDto?> UpdateUserAsync(string userId, UserAccountDto dto);
    Task<bool> DeleteUserAsync(string userId);
    Task<UserAccountDto?> ToggleUserActiveAsync(string userId);
    Task<IReadOnlyList<RolePermissionDto>> GetRolesAsync();
    Task<RolePermissionDto> UpdateRolePermissionsAsync(RolePermissionDto dto);
}

