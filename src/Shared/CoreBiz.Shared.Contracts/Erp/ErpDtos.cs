namespace CoreBiz.Shared.Contracts.Erp;

public class AccountingVoucherDto
{
    public string VoucherCode { get; set; } = string.Empty;
    public DateTime? VoucherDate { get; set; } = DateTime.Today;
    public string Type { get; set; } = "Phiếu thu";
    public string Category { get; set; } = "Bán hàng";
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Nháp";
}

public class EmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = "Phòng Kỹ thuật";
    public string Position { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime? JoinDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Đang làm việc";
}

public class PayrollEntryDto
{
    public string PayrollCode { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Period { get; set; } = DateTime.Today.ToString("yyyy-MM");
    public decimal BaseSalary { get; set; }
    public decimal Allowance { get; set; }
    public decimal Bonus { get; set; }
    public decimal Deduction { get; set; }
    public decimal NetSalary => BaseSalary + Allowance + Bonus - Deduction;
    public string Status { get; set; } = "Chờ duyệt";
}
