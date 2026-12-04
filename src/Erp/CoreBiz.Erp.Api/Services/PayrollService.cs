using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class PayrollService(IAuditLogService auditLog) : IPayrollService
{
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

    public Task<IReadOnlyList<PayrollEntryDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<PayrollEntryDto>>(_entries.ToList());

    public Task<PayrollEntryDto> CreateAsync(PayrollEntryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PayrollCode))
        {
            dto.PayrollCode = $"BL-{dto.Period.Replace("-", "")}-{_entries.Count + 1:D3}";
        }

        _entries.Insert(0, dto);
        auditLog.Record("Nhân sự", "Tiền lương", "Lập bảng lương", $"{dto.PayrollCode}: {dto.EmployeeName} - Thực lĩnh {dto.NetSalary:N0} đ");
        return Task.FromResult(dto);
    }
}
