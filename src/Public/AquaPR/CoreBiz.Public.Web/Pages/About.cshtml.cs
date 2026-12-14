using CoreBiz.Public.Web.Models;
using CoreBiz.Public.Web.Services;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class AboutModel(PublicApiService publicApi) : PageModel
{
    public CompanyProfileDto Profile { get; set; } = new();
    public IReadOnlyList<MilestoneItem> Milestones { get; set; } = [];
    public IReadOnlyList<EquipmentItem> Equipments { get; set; } = [];

    public async Task OnGetAsync()
    {
        Profile = await publicApi.GetProfileAsync(HttpContext.RequestAborted);
        Milestones = publicApi.GetMilestones();
        Equipments = publicApi.GetEquipments();
    }
}
