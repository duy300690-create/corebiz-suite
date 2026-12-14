using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class PayrollService(IAuditLogService auditLog) : IPayrollService
{
    private readonly object _sync = new();
    private readonly List<PayrollEntryDto> _entries =
    [
        new()
        {
            PayrollCode = "BL-202612-001",
            EmployeeCode = "NV001",
            EmployeeName = "Nguyễn Văn An",
            Period = "2026-12",
            BaseSalary = 24_000_000,
            Allowance = 2_500_000,
            Bonus = 3_000_000,
            Deduction = 2_100_000,
            Status = "Đã duyệt"
        },
        new()
        {
            PayrollCode = "BL-202612-002",
            EmployeeCode = "NV002",
            EmployeeName = "Trần Thị Bình",
            Period = "2026-12",
            BaseSalary = 21_000_000,
            Allowance = 2_000_000,
            Bonus = 2_500_000,
            Deduction = 1_850_000,
            Status = "Đã duyệt"
        },
        new()
        {
            PayrollCode = "BL-202612-003",
            EmployeeCode = "NV003",
            EmployeeName = "Lê Minh Cường",
            Period = "2026-12",
            BaseSalary = 16_500_000,
            Allowance = 1_500_000,
            Bonus = 1_000_000,
            Deduction = 1_450_000,
            Status = "Chờ duyệt"
        }
    ];

    private int _nextPayrollNumber = 4;

    public Task<IReadOnlyList<PayrollEntryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync) { return Task.FromResult<IReadOnlyList<PayrollEntryDto>>(_entries.ToList()); }
    }

    public Task<PayrollEntryDto> CreateAsync(PayrollEntryDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(dto.PayrollCode))
            {
                dto.PayrollCode = $"BL-{dto.Period.Replace("-", "")}-{_nextPayrollNumber++:D3}";
            }

            _entries.Insert(0, dto);
        }

        auditLog.Record("Nhân sự", "Tiền lương", "Lập bảng lương", $"{dto.PayrollCode}: {dto.EmployeeName} - Thực lĩnh {dto.NetSalary:N0} đ");
        return Task.FromResult(dto);
    }

    public Task<PayrollEntryDto?> UpdateAsync(string payrollCode, PayrollEntryDto dto, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PayrollEntryDto? existing;
        lock (_sync)
        {
            existing = _entries.FirstOrDefault(p => p.PayrollCode.Equals(payrollCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult<PayrollEntryDto?>(null);

            existing.EmployeeCode = dto.EmployeeCode;
            existing.EmployeeName = dto.EmployeeName;
            existing.Period = dto.Period;
            existing.BaseSalary = dto.BaseSalary;
            existing.Allowance = dto.Allowance;
            existing.Bonus = dto.Bonus;
            existing.Deduction = dto.Deduction;
            existing.Status = dto.Status;
        }

        auditLog.Record("Nhân sự", "Tiền lương", "Cập nhật bảng lương", $"{existing.PayrollCode}: {existing.EmployeeName} - Thực lĩnh {existing.NetSalary:N0} đ");
        return Task.FromResult<PayrollEntryDto?>(existing);
    }

    public Task<bool> DeleteAsync(string payrollCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PayrollEntryDto? existing;
        lock (_sync)
        {
            existing = _entries.FirstOrDefault(p => p.PayrollCode.Equals(payrollCode, StringComparison.OrdinalIgnoreCase));
            if (existing is null) return Task.FromResult(false);

            _entries.Remove(existing);
        }

        auditLog.Record("Nhân sự", "Tiền lương", "Xóa phiếu lương", $"{existing.PayrollCode} - {existing.EmployeeName}");
        return Task.FromResult(true);
    }

    public Task<int> DeleteByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(employeeCode)) return Task.FromResult(0);

        int removed;
        lock (_sync)
        {
            removed = _entries.RemoveAll(p => p.EmployeeCode.Equals(employeeCode, StringComparison.OrdinalIgnoreCase));
        }

        if (removed > 0)
        {
            auditLog.Record("Nhân sự", "Tiền lương", "Xóa đồng bộ theo nhân viên", $"Đã xóa {removed} phiếu lương của nhân viên {employeeCode}");
        }

        return Task.FromResult(removed);
    }
}
