using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class HrService(IAuditLogService auditLog) : IHrService
{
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

    public Task<IReadOnlyList<EmployeeDto>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<EmployeeDto>>(_employees.ToList());

    public Task<EmployeeDto> CreateAsync(EmployeeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.EmployeeCode))
        {
            dto.EmployeeCode = $"NV{_employees.Count + 1:D3}";
        }

        _employees.Insert(0, dto);
        auditLog.Record("Nhân sự", "Nhân sự", "Thêm nhân viên", $"{dto.EmployeeCode} - {dto.FullName} ({dto.Department})");
        return Task.FromResult(dto);
    }
}
