using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class UserAccessService(IAuditLogService auditLog) : IUserAccessService
{
    private readonly object _sync = new();
    private readonly List<UserAccountDto> _users =
    [
        new() { UserId = "USR-01", Username = "admin", FullName = "Võ Minh Duy", Email = "duy.vo@corebiz.vn", Department = "Ban Giám đốc", RoleName = "Quản trị viên", IsActive = true },
        new() { UserId = "USR-02", Username = "an.ketoan", FullName = "Nguyễn Văn An", Email = "an.nguyen@corebiz.vn", Department = "Phòng Kế toán", RoleName = "Kế toán trưởng", IsActive = true },
        new() { UserId = "USR-03", Username = "binh.sx", FullName = "Trần Thị Bình", Email = "binh.tran@corebiz.vn", Department = "Xưởng Sản xuất", RoleName = "Quản lý sản xuất", IsActive = true },
        new() { UserId = "USR-04", Username = "cuong.kho", FullName = "Lê Minh Cường", Email = "cuong.le@corebiz.vn", Department = "Kho vận", RoleName = "Thủ kho", IsActive = true }
    ];

    private readonly List<RolePermissionDto> _roles =
    [
        CreateRole("ADMIN", "Quản trị viên", "Toàn quyền cấu hình hệ thống & phân quyền", all: true),
        CreateRole("ACC", "Kế toán trưởng", "Quản lý chứng từ thu chi, bảng lương và duyệt thanh toán", accounting: true, payroll: true, dashboard: true),
        CreateRole("WH", "Thủ kho", "Quản lý nhập xuất tồn kho và danh mục sản phẩm", products: true, inventory: true, purchasing: true, dashboard: true),
        CreateRole("PROD", "Quản lý sản xuất", "Lập kế hoạch, điều độ lệnh sản xuất và theo dõi kho", products: true, inventory: true, production: true, dashboard: true),
        CreateRole("HR", "Nhân sự", "Quản lý hồ sơ nhân viên và lập bảng lương", hr: true, payroll: true, dashboard: true)
    ];

    private int _nextUserNumber = 5;

    public Task<IReadOnlyList<UserAccountDto>> GetUsersAsync()
    {
        lock (_sync) { return Task.FromResult<IReadOnlyList<UserAccountDto>>(_users.ToList()); }
    }

    public Task<UserAccountDto> CreateUserAsync(UserAccountDto dto)
    {
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.UserId))
            {
                dto.UserId = $"USR-{_nextUserNumber++:D2}";
            }

            _users.Insert(0, dto);
        }

        auditLog.Record("Admin", "Phân quyền", "Tạo tài khoản", $"{dto.Username} ({dto.FullName}) - Vai trò: {dto.RoleName}");
        return Task.FromResult(dto);
    }

    public Task<UserAccountDto?> UpdateUserAsync(string userId, UserAccountDto dto)
    {
        UserAccountDto? existing;
        lock (_sync)
        {
            existing = _users.FirstOrDefault(u => u.UserId.Equals(userId, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<UserAccountDto?>(null);

            existing.Username = dto.Username;
            existing.FullName = dto.FullName;
            existing.Email = dto.Email;
            existing.Department = dto.Department;
            existing.RoleName = dto.RoleName;
            existing.IsActive = dto.IsActive;
        }

        auditLog.Record("Admin", "Phân quyền", "Sửa tài khoản", $"{existing.UserId} - {existing.Username}");
        return Task.FromResult<UserAccountDto?>(existing);
    }

    public Task<bool> DeleteUserAsync(string userId)
    {
        UserAccountDto? existing;
        lock (_sync)
        {
            existing = _users.FirstOrDefault(u => u.UserId.Equals(userId, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _users.Remove(existing);
        }

        auditLog.Record("Admin", "Phân quyền", "Xóa tài khoản", $"{existing.UserId} - {existing.Username}");
        return Task.FromResult(true);
    }

    public Task<UserAccountDto?> ToggleUserActiveAsync(string userId)
    {
        UserAccountDto? user;
        lock (_sync)
        {
            user = _users.FirstOrDefault(u => u.UserId == userId);
            if (user is not null)
            {
                user.IsActive = !user.IsActive;
            }
        }

        if (user is not null)
        {
            auditLog.Record("Admin", "Phân quyền", "Đổi trạng thái tài khoản", $"{user.Username} -> {(user.IsActive ? "Kích hoạt" : "Tạm khóa")}");
        }

        return Task.FromResult(user);
    }

    public Task<IReadOnlyList<RolePermissionDto>> GetRolesAsync()
    {
        lock (_sync) { return Task.FromResult<IReadOnlyList<RolePermissionDto>>(_roles.ToList()); }
    }

    public Task<RolePermissionDto> UpdateRolePermissionsAsync(RolePermissionDto dto)
    {
        RolePermissionDto? existing;
        lock (_sync)
        {
            existing = _roles.FirstOrDefault(r => r.RoleCode == dto.RoleCode);
            if (existing is not null)
            {
                existing.Permissions = dto.Permissions;
            }
            else
            {
                _roles.Add(dto);
            }
        }

        if (existing is not null)
        {
            auditLog.Record("Admin", "Phân quyền", "Lưu ma trận quyền", $"Cập nhật quyền cho vai trò {existing.RoleName}");
            return Task.FromResult(existing);
        }

        return Task.FromResult(dto);
    }

    private static RolePermissionDto CreateRole(
        string code,
        string name,
        string desc,
        bool all = false,
        bool dashboard = false,
        bool products = false,
        bool inventory = false,
        bool production = false,
        bool accounting = false,
        bool hr = false,
        bool payroll = false,
        bool purchasing = false)
    {
        return new RolePermissionDto
        {
            RoleCode = code,
            RoleName = name,
            Description = desc,
            Permissions =
            [
                BuildPerm("dashboard", "Tổng quan & Biểu đồ", all || dashboard, false, false, false),
                BuildPerm("products", "Quản lý sản phẩm", all || products, all || products, all, all),
                BuildPerm("inventory", "Quản lý kho", all || inventory, all || inventory, all || inventory, all),
                BuildPerm("production", "Quản lý sản xuất", all || production, all || production, all || production, all),
                BuildPerm("sales", "Bán hàng & CRM", all, all, all, all),
                BuildPerm("purchasing", "Mua hàng & NCC", all || purchasing, all || purchasing, all, all),
                BuildPerm("accounting", "Kế toán", all || accounting, all || accounting, all || accounting, all),
                BuildPerm("hr", "Nhân sự", all || hr, all || hr, all || hr, all),
                BuildPerm("payroll", "Tiền lương", all || payroll, all || payroll, all || accounting, all),
                BuildPerm("access", "Phân quyền hệ thống", all, all, all, all)
            ]
        };
    }

    private static ModulePermissionDto BuildPerm(string key, string name, bool view, bool edit, bool approve, bool delete)
        => new()
        {
            ModuleKey = key,
            ModuleName = name,
            CanView = view,
            CanCreateOrEdit = edit,
            CanApprove = approve,
            CanDelete = delete
        };
}
