using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedInventoryModel(FeedErpApiService feedApi) : PageModel
{
    public List<FeedWarehouseLotDto> Lots { get; set; } = [];
    public List<FeedSkuDto> Skus { get; set; } = [];

    public async Task OnGetAsync()
    {
        try
        {
            Lots = await feedApi.GetLotsAsync();
            Skus = await feedApi.GetSkusAsync();
        }
        catch { }
    }

    public async Task<IActionResult> OnPostSaveLotAsync([FromBody] SaveLotReq req)
    {
        if (req.IsEdit) await feedApi.UpdateLotAsync(req.Data.LotCode, req.Data);
        else await feedApi.CreateLotAsync(req.Data);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteLotAsync(string lotCode)
    {
        await feedApi.DeleteLotAsync(lotCode);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostRepackAsync([FromBody] RepackDamagedRequest req)
    {
        await feedApi.RepackDamagedAsync(req);
        return new OkResult();
    }

    public class SaveLotReq { public bool IsEdit { get; set; } public FeedWarehouseLotDto Data { get; set; } = new(); }
}
