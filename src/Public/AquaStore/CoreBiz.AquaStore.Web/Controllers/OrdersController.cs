using CoreBiz.AquaStore.Web.Models;
using CoreBiz.AquaStore.Web.Services;
using CoreBiz.Shared.Contracts.AquaStore;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Web.Controllers;

public class OrdersController(AquaStoreClientService storeApi) : Controller
{
    public async Task<IActionResult> Lookup(string? q)
    {
        var orders = await storeApi.SearchOrdersAsync(q);
        return View(new LookupQuoteViewModel
        {
            SearchKeyword = q,
            Orders = orders
        });
    }

    [HttpPost]
    public async Task<IActionResult> SubmitQuote(WholesaleQuoteRequestDto quoteForm)
    {
        if (string.IsNullOrWhiteSpace(quoteForm.ContactName) || string.IsNullOrWhiteSpace(quoteForm.Phone))
        {
            TempData["QuoteError"] = "Vui lòng nhập Tên đại lý / hộ nuôi và Số điện thoại.";
            return RedirectToAction(nameof(Lookup));
        }

        var created = await storeApi.CreateQuoteAsync(quoteForm);
        var orders = await storeApi.SearchOrdersAsync(null);

        return View("Lookup", new LookupQuoteViewModel
        {
            Orders = orders,
            SubmittedQuote = created
        });
    }

    [HttpPost]
    public async Task<IActionResult> SubmitQuoteAjax([FromBody] WholesaleQuoteRequestDto? quote)
    {
        if (quote is null || string.IsNullOrWhiteSpace(quote.ContactName) || string.IsNullOrWhiteSpace(quote.Phone))
            return BadRequest(new { ok = false });

        var created = await storeApi.CreateQuoteAsync(quote);
        return Json(new { ok = true, quoteCode = created.QuoteCode });
    }
}
