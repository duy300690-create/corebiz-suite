namespace CoreBiz.Shared.Contracts.Erp;

public class ModulePermissionDto
{
    public string ModuleKey { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public bool CanView { get; set; }
    public bool CanCreateOrEdit { get; set; }
    public bool CanApprove { get; set; }
    public bool CanDelete { get; set; }
}

public class RolePermissionDto
{
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<ModulePermissionDto> Permissions { get; set; } = [];
}

public class UserAccountDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = "Phòng Kỹ thuật";
    public string RoleName { get; set; } = "Nhân viên";
    public bool IsActive { get; set; } = true;
}

public class AuditLogDto
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Actor { get; set; } = "Admin";
    public string Module { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}

public class GlobalCodeSearchResultDto
{
    public string Code { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
}
