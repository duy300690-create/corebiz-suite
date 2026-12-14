using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class AccountingModel(
    AccountingApiService accountingService,
    AppLocalizer localizer,
    ILogger<AccountingModel> logger) : PageModel
{
    public List<AccountingVoucherDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public decimal TotalIncome => Items.Where(x => x.Type == "Phiếu thu").Sum(x => x.Amount);
    public decimal TotalExpense => Items.Where(x => x.Type == "Phiếu chi").Sum(x => x.Amount);

    public async Task OnGetAsync(string? code, DateTime? fromDate, DateTime? toDate)
    {
        QueryCode = code;
        FromDate = fromDate;
        ToDate = toDate;

        try
        {
            var all = await accountingService.GetAllAsync(HttpContext.RequestAborted);
            IEnumerable<AccountingVoucherDto> query = all;

            if (fromDate.HasValue)
                query = query.Where(x => x.VoucherDate.HasValue && x.VoucherDate.Value.Date >= fromDate.Value.Date);
            if (toDate.HasValue)
                query = query.Where(x => x.VoucherDate.HasValue && x.VoucherDate.Value.Date <= toDate.Value.Date);

            Items = query.ToList();
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách chứng từ thu chi.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveVoucherRequest request)
    {
        if (request.Data.Amount <= 0)
            return BadRequest(localizer["Msg.RequiredAmount"]);

        if (request.IsEdit)
            await accountingService.UpdateAsync(request.Data.VoucherCode, request.Data, HttpContext.RequestAborted);
        else
            await accountingService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string voucherCode)
    {
        await accountingService.DeleteAsync(voucherCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync(DateTime? fromDate, DateTime? toDate)
    {
        var all = await accountingService.GetAllAsync(HttpContext.RequestAborted);
        IEnumerable<AccountingVoucherDto> query = all;
        if (fromDate.HasValue) query = query.Where(x => x.VoucherDate.HasValue && x.VoucherDate.Value.Date >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(x => x.VoucherDate.HasValue && x.VoucherDate.Value.Date <= toDate.Value.Date);

        var headers = new[] { "VoucherCode", "VoucherDate", "Type", "Category", "Description", "Amount", "Status" };
        var rows = query.Select(x => new[]
        {
            x.VoucherCode, x.VoucherDate?.ToString("yyyy-MM-dd") ?? "",
            x.Type, x.Category, x.Description, x.Amount.ToString("0"), x.Status
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"so-quy-thu-chi-{DateTime.Today:yyyyMMdd}.csv");
    }

    public IActionResult OnGetTemplateCsv()
    {
        var headers = new[] { "VoucherCode", "VoucherDate", "Type", "Category", "Description", "Amount", "Status" };
        var rows = new[]
        {
            new[] { "PT-2026-099", DateTime.Today.ToString("yyyy-MM-dd"), "Phiếu thu", "Bán hàng", "Thu tiền thanh toán hợp đồng", "50000000", "Đã duyệt" }
        };
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", "mau-import-thu-chi.csv");
    }

    public async Task<IActionResult> OnPostImportCsvAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(localizer["Msg.RequiredCsvFile"]);

        using var reader = new StreamReader(file.OpenReadStream());
        var rows = CsvHelper.ParseCsv(await reader.ReadToEndAsync());
        if (rows.Count <= 1) return BadRequest(localizer["Msg.EmptyCsvFile"]);

        var items = new List<AccountingVoucherDto>();
        foreach (var row in rows.Skip(1))
        {
            if (row.Length < 6) continue;
            items.Add(new AccountingVoucherDto
            {
                VoucherCode = row[0],
                VoucherDate = DateTime.TryParse(row[1], out var dt) ? dt : DateTime.Today,
                Type = !string.IsNullOrWhiteSpace(row[2]) ? row[2] : "Phiếu thu",
                Category = row[3],
                Description = row[4],
                Amount = decimal.TryParse(row[5], out var amt) ? amt : 0,
                Status = row.Length > 6 && !string.IsNullOrWhiteSpace(row[6]) ? row[6] : "Đã duyệt"
            });
        }

        var count = await accountingService.ImportAsync(items, HttpContext.RequestAborted);
        return new JsonResult(new { count });
    }

    public class SaveVoucherRequest
    {
        public bool IsEdit { get; set; }
        public AccountingVoucherDto Data { get; set; } = new();
    }
}

