using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedMasterModel(FeedErpApiService feedApi) : PageModel
{
    public List<FeedSkuDto> Skus { get; set; } = [];
    public List<FeedCustomerDto> Customers { get; set; } = [];
    public PeriodLockStatusDto PeriodLock { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Skus = await feedApi.GetSkusAsync();
            Customers = await feedApi.GetCustomersAsync();
            PeriodLock = (await feedApi.GetDashboardAsync()).PeriodLock;
        }
        catch { }
    }

    public async Task<IActionResult> OnPostSaveSkuAsync([FromBody] SaveSkuReq req)
    {
        if (string.IsNullOrWhiteSpace(req.Data.Name)) return BadRequest("Vui lòng nhập tên mặt hàng.");
        if (req.IsEdit) await feedApi.UpdateSkuAsync(req.Data.Sku, req.Data);
        else await feedApi.CreateSkuAsync(req.Data);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteSkuAsync(string sku)
    {
        await feedApi.DeleteSkuAsync(sku);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostSaveCustomerAsync([FromBody] SaveCustomerReq req)
    {
        if (string.IsNullOrWhiteSpace(req.Data.Name) || string.IsNullOrWhiteSpace(req.Data.ZaloPhone))
            return BadRequest("Vui lòng nhập Tên khách hàng và Số điện thoại Zalo.");
        if (req.IsEdit) await feedApi.UpdateCustomerAsync(req.Data.CustomerCode, req.Data);
        else await feedApi.CreateCustomerAsync(req.Data);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteCustomerAsync(string code)
    {
        await feedApi.DeleteCustomerAsync(code);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostToggleLockAsync()
    {
        var status = await feedApi.TogglePeriodLockAsync("Giám đốc");
        return new JsonResult(status);
    }

    public class SaveSkuReq { public bool IsEdit { get; set; } public FeedSkuDto Data { get; set; } = new(); }
    public class SaveCustomerReq { public bool IsEdit { get; set; } public FeedCustomerDto Data { get; set; } = new(); }
}
