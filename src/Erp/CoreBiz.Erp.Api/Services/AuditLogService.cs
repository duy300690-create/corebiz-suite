using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class AuditLogService : IAuditLogService
{
    private readonly List<AuditLogDto> _logs = CreateInitialLogs();

    private static List<AuditLogDto> CreateInitialLogs() =>
    [
        new() { Timestamp = DateTime.Now.AddHours(-3), Actor = "Admin", Module = "Phân quyền", Action = "Cập nhật quyền", Detail = "Cấp quyền duyệt chứng từ cho vai trò Kế toán trưởng" },
        new() { Timestamp = DateTime.Now.AddHours(-2), Actor = "Thủ kho", Module = "Kho vận", Action = "Nhập kho", Detail = "NK-2026-001: Nhập 200 cái Linh kiện nhôm CNC A1" },
        new() { Timestamp = DateTime.Now.AddMinutes(-45), Actor = "Kế toán", Module = "Kế toán", Action = "Lập phiếu thu", Detail = "PT-2026-001: Thu 125.000.000đ đơn hàng #DH-2026-001" }
    ];

    public void ResetData()
    {
        lock (_logs)
        {
            _logs.Clear();
            _logs.AddRange(CreateInitialLogs());
        }
    }

    public Task<IReadOnlyList<AuditLogDto>> GetRecentAsync()
    {
        lock (_logs)
        {
            return Task.FromResult<IReadOnlyList<AuditLogDto>>(_logs.OrderByDescending(x => x.Timestamp).ToList());
        }
    }

    public void Record(string actor, string module, string action, string detail)
    {
        lock (_logs)
        {
            _logs.Insert(0, new AuditLogDto
            {
                Timestamp = DateTime.Now,
                Actor = actor,
                Module = module,
                Action = action,
                Detail = detail
            });
        }
    }
}
