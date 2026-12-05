using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class AuditLogsModel(AuditLogApiService auditService) : PageModel
{
    public List<AuditLogDto> Logs { get; set; } = [];
    public List<string> Modules { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            Logs = await auditService.GetRecentAsync();
            Modules = Logs.Select(x => x.Module).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x).ToList();
        }
        catch
        {
            Logs = [];
        }
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var logs = await auditService.GetRecentAsync();
        var headers = new[] { "Thời gian", "Người thực hiện", "Phân hệ", "Hành động", "Chi tiết" };
        var rows = logs.Select(x => new[]
        {
            x.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
            x.Actor, x.Module, x.Action, x.Detail
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"nhat-ky-he-thong-{DateTime.Today:yyyyMMdd}.csv");
    }
}

