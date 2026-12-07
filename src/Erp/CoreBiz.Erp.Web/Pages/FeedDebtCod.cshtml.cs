using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedDebtCodModel(FeedErpApiService feedApi) : PageModel
{
    public List<FeedCustomerDto> Customers { get; set; } = [];
    public List<CodCollectionDto> Cods { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            Customers = await feedApi.GetCustomersAsync();
            Cods = await feedApi.GetCodAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostSaveCodAsync([FromBody] SaveCodReq req)
    {
        if (string.IsNullOrWhiteSpace(req.Data.CustomerName) || req.Data.Amount <= 0)
            return BadRequest("Vui lòng nhập khách hàng và số tiền thu hộ.");
        if (req.IsEdit) await feedApi.UpdateCodAsync(req.Data.CodCode, req.Data);
        else await feedApi.CreateCodAsync(req.Data);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteCodAsync(string codCode)
    {
        await feedApi.DeleteCodAsync(codCode);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostConfirmCodAsync(string codCode)
    {
        await feedApi.ConfirmCodAsync(codCode);
        return new OkResult();
    }

    public class SaveCodReq { public bool IsEdit { get; set; } public CodCollectionDto Data { get; set; } = new(); }
}
