using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedDebtCodModel(FeedErpApiService feedApi, ILogger<FeedDebtCodModel> logger) : PageModel
{
    public List<FeedCustomerDto> Customers { get; set; } = [];
    public List<CodCollectionDto> Cods { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            var ct = HttpContext.RequestAborted;
            Customers = await feedApi.GetCustomersAsync(ct);
            Cods = await feedApi.GetCodAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải dữ liệu công nợ & COD.");
        }
    }

    public async Task<IActionResult> OnPostSaveCodAsync([FromBody] SaveCodReq req)
    {
        if (string.IsNullOrWhiteSpace(req.Data.CustomerName) || req.Data.Amount <= 0)
            return BadRequest("Vui lòng nhập khách hàng và số tiền thu hộ.");
        if (req.IsEdit) await feedApi.UpdateCodAsync(req.Data.CodCode, req.Data, HttpContext.RequestAborted);
        else await feedApi.CreateCodAsync(req.Data, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteCodAsync(string codCode)
    {
        var kq = await feedApi.DeleteCodAsync(codCode, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public async Task<IActionResult> OnPostConfirmCodAsync(string codCode)
    {
        await feedApi.ConfirmCodAsync(codCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public class SaveCodReq { public bool IsEdit { get; set; } public CodCollectionDto Data { get; set; } = new(); }
}
