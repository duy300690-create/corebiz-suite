using CoreBiz.Erp.Web.Helpers;
using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class CustomersModel(
    CustomerApiService customerService,
    AppLocalizer localizer,
    ILogger<CustomersModel> logger) : PageModel
{
    public List<CustomerDto> Items { get; set; } = [];
    public string? QueryCode { get; set; }

    public async Task OnGetAsync(string? code)
    {
        QueryCode = code;
        try { Items = await customerService.GetAllAsync(HttpContext.RequestAborted); }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách khách hàng.");
            Items = [];
        }
    }

    public async Task<IActionResult> OnPostSaveAsync([FromBody] SaveCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Data.CompanyName))
            return BadRequest(localizer["Msg.RequiredCustomerName"]);

        if (request.IsEdit)
            await customerService.UpdateAsync(request.Data.CustomerCode, request.Data, HttpContext.RequestAborted);
        else
            await customerService.CreateAsync(request.Data, HttpContext.RequestAborted);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string customerCode)
    {
        await customerService.DeleteAsync(customerCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var items = await customerService.GetAllAsync(HttpContext.RequestAborted);
        var headers = new[] { "CustomerCode", "CompanyName", "ContactPerson", "Phone", "Email", "Segment", "CreditLimit", "Note" };
        var rows = items.Select(x => new[]
        {
            x.CustomerCode, x.CompanyName, x.ContactPerson, x.Phone,
            x.Email, x.Segment, x.CreditLimit.ToString("0"), x.Note
        });
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", $"khach-hang-{DateTime.Today:yyyyMMdd}.csv");
    }

    public IActionResult OnGetTemplateCsv()
    {
        var headers = new[] { "CustomerCode", "CompanyName", "ContactPerson", "Phone", "Email", "Segment", "CreditLimit", "Note" };
        var rows = new[]
        {
            new[] { "KH-010", "Công ty TNHH Cơ Khí Mới", "Trần Minh", "0909123456", "minh@cokhimoi.vn", "Doanh nghiệp (B2B)", "300000000", "Khách mới" }
        };
        return File(CsvHelper.BuildCsvBytes(headers, rows), "text/csv; charset=utf-8", "mau-import-khach-hang.csv");
    }

    public async Task<IActionResult> OnPostImportCsvAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(localizer["Msg.RequiredCsvFile"]);

        using var reader = new StreamReader(file.OpenReadStream());
        var rows = CsvHelper.ParseCsv(await reader.ReadToEndAsync());
        if (rows.Count <= 1) return BadRequest(localizer["Msg.EmptyCsvFile"]);

        var items = new List<CustomerDto>();
        foreach (var row in rows.Skip(1))
        {
            if (row.Length < 2 || string.IsNullOrWhiteSpace(row[1])) continue;
            items.Add(new CustomerDto
            {
                CustomerCode = row[0],
                CompanyName = row[1],
                ContactPerson = row.Length > 2 ? row[2] : string.Empty,
                Phone = row.Length > 3 ? row[3] : string.Empty,
                Email = row.Length > 4 ? row[4] : string.Empty,
                Segment = row.Length > 5 && !string.IsNullOrWhiteSpace(row[5]) ? row[5] : "Doanh nghiệp (B2B)",
                CreditLimit = row.Length > 6 && decimal.TryParse(row[6], out var limit) ? limit : 200_000_000,
                Note = row.Length > 7 ? row[7] : string.Empty
            });
        }

        var count = await customerService.ImportAsync(items, HttpContext.RequestAborted);
        return new JsonResult(new { count });
    }

    public class SaveCustomerRequest
    {
        public bool IsEdit { get; set; }
        public CustomerDto Data { get; set; } = new();
    }
}

