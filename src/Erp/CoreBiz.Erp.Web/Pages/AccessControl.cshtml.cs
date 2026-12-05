using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class AccessControlModel(AccessControlApiService accessService, AppLocalizer localizer) : PageModel
{
    public List<UserAccountDto> Users { get; set; } = [];
    public List<RolePermissionDto> Roles { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            Users = await accessService.GetUsersAsync();
            Roles = await accessService.GetRolesAsync();
        }
        catch
        {
            Users = [];
            Roles = [];
        }
    }

    public async Task<IActionResult> OnPostSaveUserAsync([FromBody] SaveUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.Username) || string.IsNullOrWhiteSpace(request.Data.FullName))
            return BadRequest(localizer["Msg.RequiredUser"]);

        if (request.IsEdit)
            await accessService.UpdateUserAsync(request.Data.UserId, request.Data);
        else
            await accessService.CreateUserAsync(request.Data);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteUserAsync(string userId)
    {
        await accessService.DeleteUserAsync(userId);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostToggleUserAsync(string userId)
    {
        await accessService.ToggleUserActiveAsync(userId);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostSaveRoleAsync([FromBody] RolePermissionDto role)
    {
        await accessService.UpdateRoleAsync(role);
        return new OkResult();
    }

    public class SaveUserRequest
    {
        public bool IsEdit { get; set; }
        public UserAccountDto Data { get; set; } = new();
    }
}

