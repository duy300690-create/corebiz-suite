using System.Text.Json;
using CoreBiz.Shared.Contracts.AquaStore;

namespace CoreBiz.AquaStore.Web.Services;

public interface ICartSessionService
{
    List<CartItemDto> GetCart();
    int AddItem(AquaProductDto product, int quantity);
    void UpdateQuantity(int productId, int quantity);
    void RemoveItem(int productId);
    void ClearCart();
}

public class CartSessionService(IHttpContextAccessor httpContextAccessor) : ICartSessionService
{
    private const string CartSessionKey = "AQUA_CART";

    private ISession Session => httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("HttpContext Session không khả dụng.");

    public List<CartItemDto> GetCart()
    {
        var json = Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json)) return [];
        return JsonSerializer.Deserialize<List<CartItemDto>>(json) ?? [];
    }

    public int AddItem(AquaProductDto product, int quantity)
    {
        var qty = Math.Max(1, quantity);
        var cart = GetCart();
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
        return cart.Sum(x => x.Quantity);
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item is null) return;

        if (quantity <= 0) cart.Remove(item);
        else item.Quantity = quantity;

        SaveCart(cart);
    }

    public void RemoveItem(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
    }

    public void ClearCart()
    {
        Session.Remove(CartSessionKey);
    }

    private void SaveCart(List<CartItemDto> cart)
    {
        Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }
}
