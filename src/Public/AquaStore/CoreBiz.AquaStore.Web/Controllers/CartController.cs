using System.Text.Json;
using CoreBiz.AquaStore.Web.Models;
using CoreBiz.AquaStore.Web.Services;
using CoreBiz.Shared.Contracts.AquaStore;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.AquaStore.Web.Controllers;

public class CartController(AquaStoreClientService storeApi) : Controller
{
    private const string CartSessionKey = "AQUA_CART";

    public IActionResult Index()
    {
        var vm = new CartCheckoutViewModel
        {
            Items = LoadCart()
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> AddAjax([FromBody] AddCartRequest req)
    {
        var product = await storeApi.GetProductByIdAsync(req.ProductId);
        if (product is null)
            return NotFound(new { ok = false, message = "Không tìm thấy sản phẩm." });

        var qty = Math.Max(1, req.Quantity);
        var cart = LoadCart();
        var existing = cart.FirstOrDefault(x => x.ProductId == product.Id);

        if (existing is not null)
        {
            existing.Quantity += qty;
        }
        else
        {
            cart.Add(new CartItemDto
            {
                ProductId = product.Id,
                Code = product.Code,
                Name = product.Name,
                Brand = product.Brand,
                PackSpec = product.PackSpec,
                WeightKgPerPack = product.WeightKgPerPack,
                ImageUrl = product.ImageUrl,
                Quantity = qty,
                RetailPrice = product.RetailPrice,
                WholesalePrice = product.WholesalePrice,
                DealerPrice = product.DealerPrice
            });
        }

        SaveCart(cart);
        return Json(new
        {
            ok = true,
            totalPacks = cart.Sum(x => x.Quantity),
            message = $"Đã thêm {qty} x {product.Name} vào giỏ!"
        });
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        var cart = LoadCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item is not null)
        {
            if (quantity <= 0) cart.Remove(item);
            else item.Quantity = quantity;
            SaveCart(cart);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = LoadCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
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
        var cart = LoadCart();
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

        var created = await storeApi.CreateOrderAsync(order);
        HttpContext.Session.Remove(CartSessionKey);

        return View("Index", new CartCheckoutViewModel
        {
            Items = [],
            CompletedOrder = created
        });
    }

    private List<CartItemDto> LoadCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json)) return [];
        return JsonSerializer.Deserialize<List<CartItemDto>>(json) ?? [];
    }

    private void SaveCart(List<CartItemDto> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }

    public class AddCartRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}

