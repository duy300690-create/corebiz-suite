using CoreBiz.Erp.Web.Services;
using CoreBiz.Shared.Contracts.Erp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Erp.Web.Pages;

public class FeedLogisticsModel(FeedErpApiService feedApi, ILogger<FeedLogisticsModel> logger) : PageModel
{
    public List<DispatchTripDto> Trips { get; set; } = [];

    public async Task OnGetAsync()
    {
        try { Trips = await feedApi.GetDispatchAsync(HttpContext.RequestAborted); }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Không thể tải danh sách chuyến điều vận.");
        }
    }

    public async Task<IActionResult> OnPostSaveTripAsync([FromBody] SaveTripReq req)
    {
        if (string.IsNullOrWhiteSpace(req.Data.VehiclePlate)) return BadRequest("Vui lòng nhập biển số xe/ghe.");
        if (req.IsEdit) await feedApi.UpdateDispatchAsync(req.Data.TripCode, req.Data, HttpContext.RequestAborted);
        else await feedApi.CreateDispatchAsync(req.Data, HttpContext.RequestAborted);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteTripAsync(string tripCode)
    {
        var kq = await feedApi.DeleteDispatchAsync(tripCode, HttpContext.RequestAborted);
        return kq.ThanhCong ? new OkResult() : BadRequest(kq.ThongBao);
    }

    public async Task<IActionResult> OnPostConfirmEpodAsync(string tripCode)
    {
        await feedApi.ConfirmEpodAsync(tripCode, HttpContext.RequestAborted);
        return new OkResult();
    }

    public class SaveTripReq { public bool IsEdit { get; set; } public DispatchTripDto Data { get; set; } = new(); }
}
