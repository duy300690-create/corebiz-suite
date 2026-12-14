using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class PayrollModel(
    PayrollApiService payrollService,
    AppLocalizer localizer,
    ILogger<PayrollModel> logger) : PageModel
{
    public List<PayrollEntryDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try { Items = await payrollService.GetAllAsync(HttpContext.RequestAborted); }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách bảng lương.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SavePayrollRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.EmployeeName))
            return BadRequest(localizer["Msg.RequiredEmployeeName"]);

        if (request.IsEdit)
            await payrollService.UpdateAsync(request.Data.PayrollCode, request.Data, HttpContext.RequestAborted);
        else
            await payrollService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string payrollCode)
    {
        await payrollService.DeleteAsync(payrollCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await payrollService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "Mã BL", "Mã NV", "Họ tên", "Kỳ", "Lương CB", "Phụ cấp", "Thưởng", "Khấu trừ", "Thực lĩnh", "Trạng thái" };
        var rows = items.Select(x => new[]
        {
            x.PayrollCode, x.EmployeeCode, x.EmployeeName, x.Period,
            x.BaseSalary.ToString("0"), x.Allowance.ToString("0"), x.Bonus.ToString("0"),
            x.Deduction.ToString("0"), x.NetSalary.ToString("0"), x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"bang-luong-{DateTime.Today:yyyyMMdd}.csv");
    }

    public class SavePayrollRequest
    {
        public bool IsEdit { get; set; }
        public PayrollEntryDto Data { get; set; } = new();
    }
}

