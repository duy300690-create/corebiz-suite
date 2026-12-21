using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedInventoryModel(FeedErpApiService feedApi, ILogger<FeedInventoryModel> logger) : PageModel
{
    public List<FeedWarehouseLotDto> Lots { get; set; } = [];
    public List<FeedSkuDto> Skus { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            var ct = HttpContext.RequestAborted;
            Lots = await feedApi.GetLotsAsync(ct);
            Skus = await feedApi.GetSkusAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải dữ liệu tồn kho FEFO.");
        }
    }

    public async Task<IActionResult> OnPostSaveLotAsync([FromBody] SaveLotReq req)
    {
        if (req.IsEdit) await feedApi.UpdateLotAsync(req.Data.LotCode, req.Data, HttpContext.RequestAborted);
        else await feedApi.CreateLotAsync(req.Data, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteLotAsync(string lotCode)
    {
        var kq = await feedApi.DeleteLotAsync(lotCode, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public async Task<IActionResult> OnPostRepackAsync([FromBody] RepackDamagedRequest req)
    {
        await feedApi.RepackDamagedAsync(req, HttpContext.RequestAborted);
        return new OkResult();
    }

    public class SaveLotReq { public bool IsEdit { get; set; } public FeedWarehouseLotDto Data { get; set; } = new(); }
}
