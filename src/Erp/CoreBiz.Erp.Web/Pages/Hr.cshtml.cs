using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class HrModel(
    HrApiService hrService,
    AppLocalizer localizer,
    ILogger<HrModel> logger) : PageModel
{
    public List<EmployeeDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try { Items = await hrService.GetAllAsync(HttpContext.RequestAborted); }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách nhân sự.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveEmployeeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.FullName))
            return BadRequest(localizer["Msg.RequiredEmployeeName"]);

        if (request.IsEdit)
            await hrService.UpdateAsync(request.Data.EmployeeCode, request.Data, HttpContext.RequestAborted);
        else
            await hrService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string employeeCode)
    {
        await hrService.DeleteAsync(employeeCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await hrService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "EmployeeCode", "FullName", "Department", "Position", "Email", "Phone", "JoinDate", "Status" };
        var rows = items.Select(x => new[]
        {
            x.EmployeeCode, x.FullName, x.Department, x.Position,
            x.Email, x.Phone, x.JoinDate?.ToString("yyyy-MM-dd") ?? "", x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"nhan-su-{DateTime.Today:yyyyMMdd}.csv");
    }

    public IActionResult OnGetTemplateCsv()
    {
        var headers = new[] { "EmployeeCode", "FullName", "Department", "Position", "Email", "Phone", "JoinDate", "Status" };
        var rows = new[]
        {
            new[] { "NV010", "Phạm Hoàng Nam", "Phòng Kỹ thuật", "Kỹ sư CNC", "nam.pham@corebiz.vn", "0909888777", DateTime.Today.ToString("yyyy-MM-dd"), "Đang làm việc" }
        };
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", "mau-import-nhan-su.csv");
    }

    public async Task<IActionResult> OnPostImportCsvAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(localizer["Msg.RequiredCsvFile"]);

        using var reader = new StreamReader(file.OpenReadStream());
        var rows = CsvHelper.ParseCsv(await reader.ReadToEndAsync());
        if (rows.Count <= 1) return BadRequest(localizer["Msg.EmptyCsvFile"]);

        var items = new List<EmployeeDto>();
        foreach (var row in rows.Skip(1))
        {
            if (row.Length < 2 || string.IsNullOrWhiteSpace(row[1])) continue;
            items.Add(new EmployeeDto
            {
                EmployeeCode = row[0],
                FullName = row[1],
                Department = row.Length > 2 && !string.IsNullOrWhiteSpace(row[2]) ? row[2] : "Phòng Kỹ thuật",
                Position = row.Length > 3 ? row[3] : string.Empty,
                Email = row.Length > 4 ? row[4] : string.Empty,
                Phone = row.Length > 5 ? row[5] : string.Empty,
                JoinDate = row.Length > 6 && DateTime.TryParse(row[6], out var dt) ? dt : DateTime.Today,
                Status = row.Length > 7 && !string.IsNullOrWhiteSpace(row[7]) ? row[7] : "Đang làm việc"
            });
        }

        var count = await hrService.ImportAsync(items, HttpContext.RequestAborted);
        return new JsonResult(new { count });
    }

    public class SaveEmployeeRequest
    {
        public bool IsEdit { get; set; }
        public EmployeeDto Data { get; set; } = new();
    }
}

