using CoreBiz.AquaStore.Web.Models;
using CoreBiz.AquaStore.Web.Services;
using CoreBiz.Shared.Contracts.AquaStore;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Web.Controllers;

public class CartController(
    AquaStoreClientService storeApi,
    ICartSessionService cartService) : Controller
{
    public IActionResult Index()
    {
        var vm = new CartCheckoutViewModel
        {
            Items = cartService.GetCart()
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> AddAjax([FromBody] AddCartRequest req)
    {
        var product = await storeApi.GetProductByIdAsync(req.ProductId, HttpContext.RequestAborted);
        if (product is null)
            return NotFound(new { ok = false, message = "Không tìm thấy sản phẩm." });

        var qty = Math.Max(1, req.Quantity);
        var totalPacks = cartService.AddItem(product, qty);

        return Json(new
        {
            ok = true,
            totalPacks,
            message = $"Đã thêm {qty} x {product.Name} vào giỏ!"
        });
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        cartService.UpdateQuantity(productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        cartService.RemoveItem(productId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(
        string customerName,
        string phone,
        string deliveryAddress,
        string paymentMethod,
        string? note)
    {
        var cart = cartService.GetCart();
        if (cart.Count == 0)
        {
            TempData["CartError"] = "Giỏ hàng đang trống, vui lòng chọn sản phẩm trước khi đặt.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(deliveryAddress))
        {
            TempData["CartError"] = "Vui lòng điền đầy đủ Tên hộ nuôi/Đại lý, Số điện thoại và Địa chỉ ao/trại.";
            return RedirectToAction(nameof(Index));
        }

        var order = new AquaOrderDto
        {
            CustomerName = customerName.Trim(),
            Phone = phone.Trim(),
            DeliveryAddress = deliveryAddress.Trim(),
            PaymentMethod = paymentMethod,
            Note = note?.Trim() ?? string.Empty,
            Items = cart
        };

        var created = await storeApi.CreateOrderAsync(order, HttpContext.RequestAborted);
        cartService.ClearCart();

        return View("Index", new CartCheckoutViewModel
        {
            Items = [],
            CompletedOrder = created
        });
    }

    public class AddCartRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}

