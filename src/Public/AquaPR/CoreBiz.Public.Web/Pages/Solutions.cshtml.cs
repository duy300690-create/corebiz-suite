using CoreBiz.Public.Web.Models;
using CoreBiz.Public.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoreBiz.Public.Web.Pages;

public class SolutionsModel(PublicApiService publicApi) : PageModel
{
    public IReadOnlyList<FaqItem> Faqs { get; set; } = [];
    public IReadOnlyList<EquipmentItem> Equipments { get; set; } = [];

    public void OnGet()
    {
        Faqs = publicApi.GetFaqs();
        Equipments = publicApi.GetEquipments();
    }
}
