using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Erp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccessControlController(IUserAccessService userAccessService) : ControllerBase
{
    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserAccountDto>>> GetUsers()
        => Ok(await userAccessService.GetUsersAsync());

    [HttpPost("users")]
    public async Task<ActionResult<UserAccountDto>> CreateUser([FromBody] UserAccountDto dto)
        => Ok(await userAccessService.CreateUserAsync(dto));

    [HttpPut("users/{userId}")]
    public async Task<ActionResult<UserAccountDto>> UpdateUser(string userId, [FromBody] UserAccountDto dto)
    {
        var updated = await userAccessService.UpdateUserAsync(userId, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("users/{userId}")]
    public async Task<IActionResult> DeleteUser(string userId)
        => await userAccessService.DeleteUserAsync(userId) ? NoContent() : NotFound();

    [HttpPost("users/{userId}/toggle")]
    public async Task<ActionResult<UserAccountDto>> ToggleUser(string userId)
    {
        var user = await userAccessService.ToggleUserActiveAsync(userId);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("roles")]
    public async Task<ActionResult<IReadOnlyList<RolePermissionDto>>> GetRoles()
        => Ok(await userAccessService.GetRolesAsync());

    [HttpPut("roles")]
    public async Task<ActionResult<RolePermissionDto>> UpdateRole([FromBody] RolePermissionDto dto)
        => Ok(await userAccessService.UpdateRolePermissionsAsync(dto));
}

