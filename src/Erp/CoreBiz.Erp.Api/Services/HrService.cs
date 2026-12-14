using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class HrService(IAuditLogService auditLog, IPayrollService payrollService) : IHrService
{
    private readonly object _sync = new();
    private readonly List<EmployeeDto> _employees =
    [
        new()
        {
            EmployeeCode = "NV001",
            FullName = "Nguyễn Văn An",
            Department = "Phòng Kế toán",
            Position = "Kế toán trưởng",
            Email = "an.nguyen@corebiz.vn",
            Phone = "0901234567",
            JoinDate = new DateTime(2022, 4, 15),
            Status = "Đang làm việc"
        },
        new()
        {
            EmployeeCode = "NV002",
            FullName = "Trần Thị Bình",
            Department = "Xưởng Sản xuất",
            Position = "Quản đốc phân xưởng",
            Email = "binh.tran@corebiz.vn",
            Phone = "0907654321",
            JoinDate = new DateTime(2023, 1, 10),
            Status = "Đang làm việc"
        },
        new()
        {
            EmployeeCode = "NV003",
            FullName = "Lê Minh Cường",
            Department = "Kho vận",
            Position = "Trưởng bộ phận kho",
            Email = "cuong.le@corebiz.vn",
            Phone = "0912345678",
            JoinDate = new DateTime(2024, 6, 1),
            Status = "Đang làm việc"
        }
    ];

    private int _nextEmployeeNumber = 4;

    public Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<EmployeeDto>>(_employees.ToList()); }
    }

    public Task<EmployeeDto> CreateAsync(EmployeeDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.EmployeeCode))
            {
                dto.EmployeeCode = $"NV{_nextEmployeeNumber++:D3}";
            }

            _employees.Insert(0, dto);
        }

        auditLog.Record("Nhân sự", "Nhân sự", "Thêm nhân viên", $"{dto.EmployeeCode} - {dto.FullName} ({dto.Department})");
        return Task.FromResult(dto);
    }

    public Task<EmployeeDto?> UpdateAsync(string employeeCode, EmployeeDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EmployeeDto? existing;
        lock (_sync)
        {
            existing = _employees.FirstOrDefault(e => e.EmployeeCode.Equals(employeeCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<EmployeeDto?>(null);

            existing.FullName = dto.FullName;
            existing.Department = dto.Department;
            existing.Position = dto.Position;
            existing.Email = dto.Email;
            existing.Phone = dto.Phone;
            existing.JoinDate = dto.JoinDate;
            existing.Status = dto.Status;
        }

        auditLog.Record("Nhân sự", "Nhân sự", "Cập nhật nhân viên", $"{existing.EmployeeCode} - {existing.FullName}");
        return Task.FromResult<EmployeeDto?>(existing);
    }

    public async Task<bool> DeleteAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EmployeeDto? existing;
        lock (_sync)
        {
            existing = _employees.FirstOrDefault(e => e.EmployeeCode.Equals(employeeCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return false;

            _employees.Remove(existing);
        }

        await payrollService.DeleteByEmployeeCodeAsync(existing.EmployeeCode, cancellationToken);
        auditLog.Record("Nhân sự", "Nhân sự", "Xóa nhân viên", $"{existing.EmployeeCode} - {existing.FullName}");
        return true;
    }

    public Task<int> ImportAsync(IReadOnlyList<EmployeeDto> items, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var importedCount = 0;
        lock (_sync)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.FullName)) continue;
                if (string.IsNullOrWhiteSpace(item.EmployeeCode))
                {
                    item.EmployeeCode = $"NV{_nextEmployeeNumber++:D3}";
                }

                var existing = _employees.FirstOrDefault(e => e.EmployeeCode.Equals(item.EmployeeCode, StringComparison.OrdinalIgnoreCase));
                if (existing is not null)
                {
                    existing.FullName = item.FullName;
                    existing.Department = item.Department;
                    existing.Position = item.Position;
                    existing.Email = item.Email;
                    existing.Phone = item.Phone;
                    existing.JoinDate = item.JoinDate;
                    existing.Status = item.Status;
                }
                else
                {
                    _employees.Insert(0, item);
                }

                importedCount++;
            }
        }

        if (importedCount > 0)
        {
            auditLog.Record("Nhân sự", "Nhân sự", "Import CSV", $"Đã nhập/cập nhật {importedCount} hồ sơ nhân viên.");
        }

        return Task.FromResult(importedCount);
    }
}
